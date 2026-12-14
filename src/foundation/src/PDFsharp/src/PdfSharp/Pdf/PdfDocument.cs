// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Internal;
using PdfSharp.Internal.OpenType;
using PdfSharp.Drawing;
using PdfSharp.Events;
using PdfSharp.Logging;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Attachments;
using PdfSharp.Pdf.Filters;
using PdfSharp.Pdf.Forms;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Metadata;
using PdfSharp.Pdf.PdfA;
using PdfSharp.Pdf.Security;
using PdfSharp.Pdf.Signatures;
using PdfSharp.Pdf.Structure;
using PdfSharp.PlugIn;
using PdfSharp.UniversalAccessibility;
using System.Reflection;
using System.Runtime.InteropServices;
using static PdfSharp.Pdf.PdfDictionary;

// Re/Sharper disable InconsistentNaming
// Re/Sharper disable ConvertPropertyToExpressionBody

namespace PdfSharp.Pdf
{
    /// <summary>
    /// Represents a PDF document.
    /// </summary>
    [DebuggerDisplay("(Name={" + nameof(Name) + "})")] // A unique name makes debugging easier.
    public sealed class PdfDocument : IDisposable
    {
        /// <summary>
        /// Creates a new PDF document in memory.
        /// To open an existing PDF file, use the PdfReader class.
        /// </summary>
        public PdfDocument()
        {
            PdfSharpLicense.CheckLicense();
            PdfSharpLogHost.Logger.PdfDocumentCreated(Name);
            CreationDate = DateTimeOffset.Now;
            State = DocumentState.Created;
            _version = 17;
            Initialize();
            Info.CreationDate = CreationDate;
        }

        /// <summary>
        /// Creates a new PDF document with the specified file name. The file is immediately created and kept
        /// locked until the document is closed. At that time the document is saved automatically.
        /// Do not call Save for documents created with this constructor, just call Close.
        /// To open an existing PDF file and import it, use the PdfReader class.
        /// </summary>
        public PdfDocument(string outputFilename) : this()
        {
            OutStream = new FileStream(outputFilename, FileMode.Create);
        }

        /// <summary>
        /// Creates a new PDF document using the specified stream.
        /// The stream won’t be used until the document is closed. At that time the document is saved automatically.
        /// Do not call Save for documents created with this constructor, just call Close.
        /// To open an existing PDF file, use the PdfReader class.
        /// </summary>
        public PdfDocument(Stream outputStream)
        {
            PdfSharpLicense.CheckLicense();
            CreationDate = DateTimeOffset.Now;
            State = DocumentState.Created;
            _version = 14;
            Initialize();
            Info.CreationDate = CreationDate;

            OutStream = outputStream;
        }

        internal PdfDocument(Lexer lexer)
        {
            PdfSharpLicense.CheckLicense();
            CreationDate = DateTimeOffset.Now;
            State = DocumentState.Imported;

            //_info = new PdfInfo(this);
            //_pages = new PdfPages(this);
            //_fontTable = new PdfFontTable();
            //_catalog = new PdfCatalog(this);
            ////_font = new PdfFont();
            //_objects = new PdfObjectTable(this);
            //_trailer = new PdfTrailer(this);
            IrefTable = new PdfCrossReferenceTable(this);
            Lexer = lexer;
        }

        void Initialize()
        {
            //_info = new PdfInfo(this);
            _fontTable = new PdfFontTable(this);
            _imageTable = new PdfImageTable(this);
            IrefTable = new PdfCrossReferenceTable(this);
            Trailer = new PdfTrailer(this);
            Trailer.CreateNewDocumentIDs();
        }

        /// <summary>
        /// Why we need XML documentation here?
        /// </summary>
        ~PdfDocument()
        {
            Dispose(false);
        }

        /// <summary>
        /// Disposes all references to this document stored in other documents. This function should be called
        /// for documents you finished importing pages from. Calling Dispose is technically not necessary but
        /// useful for earlier reclaiming memory of documents you do not need anymore.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        void Dispose(bool disposing)
        {
            if (State != DocumentState.Disposed)
            {
                Events.OnDisposed(this, new DocumentEventArgs(this)); // MaOs4StLa Review.

                if (disposing)
                {
                    // Dispose managed resources.
                    if (OutStream is not null)
                    {
                        ((IDisposable)OutStream).Dispose();
                    }
                }
                //PdfDocument.Gob.DetachDocument(Handle);
            }

            State = DocumentState.Disposed | DocumentState.Saved;
        }

        /// <summary>
        /// Gets or sets a user-defined object that contains arbitrary information associated with this document.
        /// The tag is not used by PDFsharp.
        /// </summary>
        public object? Tag { get; set; }

        /// <summary>
        /// Sets PDF/A part and conformance level for the document.
        /// After once set it cannot be changed.
        /// </summary>
        public void SetPdfA(PdfAFormat format)
            => GetPdfAManager().SetFormat(format);

        /// <summary>
        /// Gets a value indicating that you create a PDF/A conform document.
        /// This function is temporary and will change in the future.
        /// </summary>
        public bool IsPdfA => PdfAManager is { IsPdfADocument: true };

        /// <summary>
        /// Encapsulates the document’s events.
        /// </summary>
        public DocumentEvents Events => _documentEvents ??= new();

        DocumentEvents? _documentEvents;

        /// <summary>
        /// Encapsulates the document’s render events.
        /// </summary>
        public RenderEvents RenderEvents => _renderEvents ??= new();

        RenderEvents? _renderEvents;

        /// <summary>
        /// Gets or sets a value used to distinguish PdfDocument objects.
        /// The name is not used by PDFsharp.
        /// </summary>
        internal string Name { get; set; } = NewName();

        /// <summary>
        /// Get a new default name for a new document.
        /// </summary>
        static string NewName()
        {
#if DEBUG_
            if (PdfDocument._nameCount == 57)
                _ = typeof(int);
#endif
            return "Document #" + ++_nameCount;
        }

        static int _nameCount;

        internal bool CanModify => OpenMode == PdfDocumentOpenMode.Modify;

        /// <summary>
        /// Gets or sets a value indicating whether to save a document even if it is imported.
        /// For development and unit testing only.
        /// </summary>
        internal bool SaveAnyway { get; set; }

        /// <summary>
        /// Closes this instance.
        /// Saves the document if the PdfDocument was created with a filename or a stream.
        /// </summary>
        public void Close()
        {
            if (OutStream != null)
            {
                if (!CanModify)
                    throw new InvalidOperationException(PsMsgs.CannotModify);

                EnsureNotYetSaved();

                // Get security handler if document gets encrypted.
                var effectiveSecurityHandler = SecurityManager.GetEffectiveSecurityHandler(this);

                var writer = new PdfWriter(OutStream, this, effectiveSecurityHandler);
                try
                {
                    DoSaveAsync(writer).GetAwaiter().GetResult();
                }
                finally
                {
                    writer.Close();
                }
            }
        }

        /// <summary>
        /// Saves the document to the specified path. If a file already exists, it will be overwritten.
        /// </summary>
        public void Save(string path)
        {
            // Safely call the async version on the current thread.
            SaveAsync(path).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Saves the document async to the specified path. If a file already exists, it will be overwritten.
        /// The async version of save is useful if you want to create a signed PDF file with a time stamp.
        /// A time stamp server should be accessed asynchronously, and therefore we introduced this function.
        /// </summary>
        public async Task SaveAsync(string path)
        {
            EnsureNotYetSaved();

            if (!SaveAnyway && !CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);

            // We need ReadWrite when adding a signature. Write is sufficient if not adding a signature.
            var fileAccess = DigitalSignatureHandler == null ? FileAccess.Write : FileAccess.ReadWrite;

            // ReSharper disable once UseAwaitUsing because we need no DisposeAsync for a simple FileStream.
            using var stream = new FileStream(path, FileMode.Create, fileAccess, FileShare.None);
            await SaveAsync(stream).ConfigureAwait(false);
        }

        /// <summary>
        /// Saves the document to the specified stream.
        /// </summary>
        public void Save(Stream stream, bool closeStream = false)
        {
            // Safely call the async version on the current thread.
            SaveAsync(stream, closeStream).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Saves the document to the specified stream.
        /// The async version of save is useful if you want to create a signed PDF file with a time stamp.
        /// A time stamp server should be accessed asynchronously, and therefore we introduced this function.
        /// </summary>
        public async Task SaveAsync(Stream stream, bool closeStream = false)
        {
            EnsureNotYetSaved();

            if (!stream.CanWrite)
                throw new InvalidOperationException(PsMsgs.StreamMustBeWritable);

            if (!SaveAnyway && !CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);

            // #PDF-A
            if (IsPdfA)
                PrepareForPdfA();

            // TODO_OLD: more diagnostic checks
            string message = "";
            if (!CanSave(ref message))
                throw new PdfSharpException(message);

            // Get security handler if document gets encrypted.
            var effectiveSecurityHandler = SecurityManager.GetEffectiveSecurityHandler(this);

            PdfWriter? writer = null;
            try
            {
                writer = new(stream, this, effectiveSecurityHandler);
                await DoSaveAsync(writer).ConfigureAwait(false);
            }
            finally
            {
                if (stream != null!)
                {
                    if (closeStream)
                    {
                        stream.Close();
                    }
                    else
                    {
                        if (stream is { CanRead: true, CanSeek: true })
                            stream.Position = 0; // Reset the stream position if the stream is kept open.
                    }
                }

                writer?.Close(closeStream);
            }
        }

        /// <summary>
        /// Implements saving a PDF file.
        /// </summary>
        async Task DoSaveAsync(PdfWriter writer)
        {
            PdfSharpLogHost.Logger.PdfDocumentSaved(Name);

            if (_pages == null || _pages.Count == 0)
            {
                if (OutStream != null)
                {
                    // Give feedback if the wrong constructor was used.
                    throw new InvalidOperationException(
                        "Cannot save a PDF document with no pages. Do not use \"public PdfDocument(string filename)\" or " +
                        "\"public PdfDocument(Stream outputStream)\" if you want to open an existing PDF document from a file or stream. " +
                        "Use PdfReader.Open() for that purpose.");
                }

                throw new InvalidOperationException("Cannot save a PDF document with no pages.");
            }

            try
            {
                // Prepare for signing.
                if (DigitalSignatureHandler != null)
                    await DigitalSignatureHandler.AddSignatureComponentsAsync().ConfigureAwait(false);

                // Remove XRefTrailer
                if (Trailer is PdfCrossReferenceStream crossReferenceStream)
                {
                    Trailer = new PdfTrailer(crossReferenceStream);
                }

                var effectiveSecurityHandler = SecurityManager.GetEffectiveSecurityHandler(this);
                if (effectiveSecurityHandler != null)
                {
                    if (effectiveSecurityHandler.Reference == null)
                        IrefTable.Add(effectiveSecurityHandler);
                    else
                        Debug.Assert(IrefTable.Contains(effectiveSecurityHandler.ObjectID));
                    Trailer.Elements[PdfTrailer.Keys.Encrypt] = effectiveSecurityHandler.RequiredReference;
                }
                else
                    Trailer.Elements.Remove(PdfTrailer.Keys.Encrypt);

                PrepareForSave();

                effectiveSecurityHandler?.PrepareForWriting();

                writer.WriteFileHeader(this);
                var irefs = IrefTable.AllReferences;
                int count = irefs.Length;
                for (int idx = 0; idx < count; idx++)
                {
                    PdfReference iref = irefs[idx];
#if DEBUG_
                    if (iref.ObjectNumber == 18)
                        _ = typeof(int);
#endif
                    iref.Position = writer.Position;

                    var obj = iref.Value;

                    // Enter indirect object in SecurityHandler to allow object encryption key generation for this object.
                    effectiveSecurityHandler?.EnterObject(obj.ObjectID);

                    obj.WriteObject(writer);
                }

                // Leaving only the last indirect object in SecurityHandler is sufficient, as this is the first time no indirect object is entered anymore.
                effectiveSecurityHandler?.LeaveObject();

                // ReSharper disable once RedundantCast because it is redundant only if SizeType is 64 bit.
                var startXRef = (SizeType)writer.Position;
                IrefTable.WriteObject(writer);
                writer.WriteRaw("trailer\n");
                Trailer.Elements.SetInteger("/Size", count + 1);
                Trailer.WriteObject(writer);
                writer.WriteEof(this, startXRef);

                // #Signature: What about encryption + signing ??
                // Prepare for signing.
                if (DigitalSignatureHandler != null)
                    await DigitalSignatureHandler.ComputeSignatureAndRange(writer).ConfigureAwait(false);

                //if (encrypt)
                //{
                //  state &= ~DocumentState.SavingEncrypted;
                //  //_securitySettings.SecurityHandler.EncryptDocument();
                //}
            }
            finally
            {
                //await writer.Stream.FlushAsync().ConfigureAwait(false);  // TODO StL: better call the async version?
                writer.Stream.Flush();
                // Do not close the stream writer here.
                State |= DocumentState.Saved;
            }
        }

        void PrepareForPdfA() // Just a first hack.
        {
            var internals = Internals;

            //Debug.Assert(_uaManager != null);
            // UAManager sets MarkInformation.
            if (UAManager == null)
            {
                // Marked must be true in MarkInfo.
                var markInfo = new PdfMarkInformation();
                //internals.AddObject(markInfo);

                markInfo.Elements.SetBoolean(PdfMarkInformation.Keys.Marked, true);
                //internals.Catalog.Elements.SetReference(PdfCatalog.Keys.MarkInfo, markInfo);
                internals.Catalog.Elements.Add(PdfCatalog.Keys.MarkInfo, markInfo);
            }

            var outputIntentsArray = new PdfArray(this);
            //internals.AddObject(outputIntentsArray);
            var outputIntents = new PdfDictionary(this);
            outputIntentsArray.Elements.Add(outputIntents);

            outputIntents.Elements.Add("/Type", new PdfName("/OutputIntent"));
            outputIntents.Elements.Add("/S", new PdfName("/GTS_PDFA1"));
            outputIntents.Elements.Add("/OutputConditionIdentifier", new PdfString("sRGB"));
            outputIntents.Elements.Add("/RegistryName", new PdfString("http://www.color.org"));
            outputIntents.Elements.Add("/Info", new PdfString("Creator: ColorOrg     Manufacturer:IEC    Model:sRGB"));

            var profileStream = Assembly.GetExecutingAssembly()
                                    .GetManifestResourceStream("PdfSharp.Resources.sRGB2014.icc")
                                ?? throw new InvalidOperationException("Embedded color profile was not found.");

            var profile = new byte[profileStream.Length];
            var read = profileStream.Read(profile, 0, (int)profileStream.Length);
            if (read != profileStream.Length)
                throw new InvalidOperationException("Embedded color profile was not read.");

            var fd = new FlateDecode();
            byte[] profileCompressed = fd.Encode(profile, Options.FlateEncodeMode);

            var profileObject = new PdfDictionary(this);
            IrefTable.Add(profileObject);
            profileObject.Stream = new PdfDictionary.PdfStream(profileCompressed, profileObject);
            profileObject.Elements.SetInteger("/N", 3);
            profileObject.Elements.SetInteger(PdfStream.Keys.Length, profileCompressed.Length);
            profileObject.Elements.SetName(PdfStream.Keys.Filter, "/FlateDecode");

            outputIntents.Elements.Add("/DestOutputProfile", profileObject.RequiredReference);
            //internals.Catalog.Elements.SetReference(PdfCatalog.Keys.OutputIntents, outputIntentsArray);
            internals.Catalog.Elements.Add(PdfCatalog.Keys.OutputIntents, outputIntentsArray);
        }

        /// <summary>
        /// Dispatches PrepareForSave to the objects that need it.
        /// </summary>
        void PrepareForSave()
        {
            // The Creator is called “Application” in Acrobat.
            // The Producer is called “Created by” in Acrobat.

            // Set Creator if value is undefined. This is the 'application' in Adobe Reader.
            //if (Info.Elements[PdfDocumentInformation.Keys.Creator] is null) // TODO #US373 Just a null check.
            if (!Info.Elements.HasValue(PdfDocumentInformation.Keys.Creator)) // #US373
                Info.Creator = PdfSharpProductVersionInformation.Producer;

            // We set Producer if it is not yet set.
#if true // TODO clean up
            var pdfProducer = DefaultProducer.Trim();
#else
            var pdfProducer = PdfSharpProductVersionInformation.Creator;
#if DEBUG
            // Add OS suffix only in DEBUG build.
            pdfProducer += $" under {RuntimeInformation.OSDescription}";
#endif
#endif
            // Keep original producer if file was imported. This is “PDF created by” in Adobe Reader.
            var producer = RemoveLicenseInfoAndTrim(Info.Producer);
            
#if true
            // If the document has no producer, simply set it.
            if (producer.Length == 0)
                producer = pdfProducer;
            // If the document’s producer is already the one, we want to set, leave it.
            // Otherwise, append the original producer to the new one.
            else if (producer != pdfProducer)
            {
                // Prevent endless concatenation if file is edited with PDFsharp more than once.
                // If already present, the part in "(Original ...)" shall remain.
                const string originalProducerBegin = " (Original: ";
                var originalProducerBeginPos = producer.LastIndexOf(originalProducerBegin, StringComparison.InvariantCulture);
                if (originalProducerBeginPos > 0)
                {
                    originalProducerBeginPos += originalProducerBegin.Length;

                    // OriginalProducerEndPos shall be the position of the closing brace belonging to "(Original", or producer.Length if it is missing.
                    var originalProducerEndPos = producer.Length;
                    var bracesLevel = 1;
                    for (var i = originalProducerBeginPos; i < producer.Length; i++)
                    {
                        var c = producer[i];
                        if (c == '(')
                            bracesLevel++;
                        else if (c == ')' && --bracesLevel == 0)
                        {
                            originalProducerEndPos = i;
                            break;
                        }
                    }

                    // Temporarily update producer to the original producer only.
                    producer = producer[originalProducerBeginPos..originalProducerEndPos];
                }
                // With no "(Original ...)" found, producer contains still the original value read.

                // Set the current producer and append the original producer value.
                producer = $"{pdfProducer}{originalProducerBegin}{producer})";
            }
#else
            if (producer.Length == 0)
            {
                producer = pdfProducer;
            }
            else
            {

                // Prevent endless concatenation if file is edited with PDFsharp more than once.
                if (!producer.StartsWith(PdfSharpProductVersionInformation.Title, StringComparison.Ordinal))
                    producer = $"{pdfProducer} (Original: {producer})";
            }
#endif

            Info.Elements.SetString(PdfDocumentInformation.Keys.Producer, producer);

            PrepareForSaveCallback?.Invoke(this);

            // Prepare used fonts.
            _fontTable?.PrepareForSave();

            // Let catalog do the rest.
            Catalog.PrepareForSave();

            // #PDF-UA  // TODO rewrite
            // Create PdfMetadata now to include the final document information in XMP generation.
            //Catalog.Elements.SetReference(PdfCatalog.Keys.Metadata, new PdfMetadata(this));
#if true
            // Remove all unreachable objects (e.g. from deleted pages).
            int removed = IrefTable.Compact();
            if (removed != 0 && PdfSharpLogHost.Logger.IsEnabled(LogLevel.Information))
            {
                PdfSharpLogHost.Logger.LogInformation(
                    $"PrepareForSave: Number of deleted unreachable objects: {removed}");
            }

            IrefTable.Renumber();
#endif

            string RemoveLicenseInfoAndTrim(string prod)
            {
                var licenseInfoStart = prod.IndexOf("(AGPL license", StringComparison.InvariantCulture);
                if (licenseInfoStart == -1)
                    licenseInfoStart = prod.IndexOf("(Commercial license", StringComparison.InvariantCulture);
                if (licenseInfoStart == -1)
                    return prod.Trim();

                // Look for the appropriate bracket to close license info.
                var length = prod.Length;
                var licenseInfoEnd = licenseInfoStart + 1;
                var bracketsLevel = 1;
                for (; licenseInfoEnd < length; licenseInfoEnd++)
                {
                    var c = prod[licenseInfoEnd];
                    if (c == '(')
                        bracketsLevel++;
                    else if (c == ')')
                        bracketsLevel--;

                    if (bracketsLevel == 0)
                        break;
                }

                // Retain text after license info.
                var producerPart2Start = licenseInfoEnd + 1;
                if (producerPart2Start > length)
                    producerPart2Start = length;

                var producerPart1 = prod[..licenseInfoStart].Trim();
                var producerPart2 = prod[producerPart2Start..length].Trim();

                prod = producerPart1;
                if (!String.IsNullOrEmpty(producerPart2))
                    prod += $" {producerPart2}";

                return prod;
            }
        }

        /// <summary>
        /// Allows running external code on PrepareForSave.
        /// </summary>
        internal static Action<object>? PrepareForSaveCallback { private get; set; }

        /// <summary>
        /// Determines whether the document can be saved.
        /// </summary>
        public bool CanSave(ref string message)
        {
            if (!SecurityManager.CanSave(this, ref message))
                return false;

            if ((State & DocumentState.Saved) != 0)
            {
                message = "The document was already saved and cannot be saved twice.";
                return false;
            }

            message = "";
            return true;
        }

        internal bool HasVersion(string version)
            => String.CompareOrdinal(Catalog.Version, version) >= 0;

        /// <summary>
        /// Gets the document options used for saving the document.
        /// </summary>
        public PdfDocumentOptions Options
            => _options ??= new PdfDocumentOptions(this);

        PdfDocumentOptions? _options;

        /// <summary>
        /// Gets PDF specific document settings.
        /// </summary>
        public PdfDocumentSettings Settings
            => _settings ??= new PdfDocumentSettings(this);

        PdfDocumentSettings? _settings;

        ///// <summary>
        ///// NYI Indicates whether large objects are written immediately to the output stream to reduce
        ///// memory consumption.
        ///// </summary>
        //internal bool EarlyWrite => false;

        /// <summary>
        /// Gets or sets the PDF version number as integer. Return value 14 e.g. means PDF 1.4 / Acrobat 5 etc.
        /// </summary>
        public int Version
        {
            get => _version;
            set
            {
                EnsureNotYetSaved();

                if (!CanModify)
                    throw new InvalidOperationException(PsMsgs.CannotModify);
                if (value is < 12 or > 20) // TODO_OLD not really implemented
                    throw new ArgumentException(PsMsgs.InvalidVersionNumber(value), nameof(value));
                _version = value;
            }
        }

        internal void SetVersion(int version) => _version = version;

        int _version;

        /// <summary>
        /// Adjusts the version if the current version is lower than the required version.
        /// Version is not adjusted for inconsistent files in ReadOnly mode.
        /// </summary>
        /// <param name="requiredVersion">The minimum version number to set version to.</param>
        /// <returns>True, if Version was modified.</returns>
        public bool SetRequiredVersion(int requiredVersion)
        {
            EnsureNotYetSaved();

            if (requiredVersion > Version && CanModify)
            {
                Version = requiredVersion;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the number of pages in the document.
        /// </summary>
        public int PageCount
        {
            get
            {
                EnsureNotYetSaved();

#if true
                return Pages.Count;
#else
                if (CanModify)
                    return Pages.Count;
                // PdfOpenMode is InformationOnly.
                var pageTreeRoot = (PdfDictionary?)Catalog.Elements.GetObject(PdfCatalog.Keys.Pages);
                return pageTreeRoot?.Elements.GetInteger(PdfPages.Keys.Count) ?? 0;
#endif
            }
        }

        /// <summary>
        /// Gets the file size of the document.
        /// </summary>
        public SizeType FileSize { get; internal set; }

        /// <summary>
        /// Gets the full qualified file name if the document was read form a file, or an empty string otherwise.
        /// </summary>
        public string FullPath { get; internal set; } = "";

        /// <summary>
        /// Gets a Guid that uniquely identifies this instance of PdfDocument.
        /// </summary>
        public Guid Guid { get; } = Guid.NewGuid();

        //readonly Guid _guid = Guid.NewGuid();

        internal DocumentHandle Handle
            => _handle ??= new(this);

        DocumentHandle? _handle;

        /// <summary>
        /// Returns a value indicating whether the document was newly created or opened from an existing document.
        /// Returns true if the document was opened with the PdfReader.Open function, false otherwise.
        /// </summary>
        public bool IsImported => (State & DocumentState.Imported) != 0;

        /// <summary>
        /// Returns a value indicating whether preparing the interactive form and the annotations
        /// failed while the document was read. If it is true, <see cref="AcroForm"/> and the
        /// annotations of the pages may be incomplete or missing; the pages and their content are
        /// not affected. Callers that rely on the form must check this and report a problem of
        /// their own instead of working with an empty set of fields.
        /// </summary>
        public bool FormObjectsIncomplete { get; internal set; }

        /// <summary>
        /// Returns a value indicating whether the document is read only or can be modified.
        /// </summary>
        public bool IsReadOnly => (OpenMode != PdfDocumentOpenMode.Modify);

        /// <summary>
        /// Gets information about the document.
        /// </summary>
        public PdfDocumentInformation Info => _info ??= Trailer.Info;

        PdfDocumentInformation? _info; // Never changes if once created.

        /// <summary>
        /// This function is intended to be undocumented.
        /// </summary>
        public PdfCustomValues? CustomValues
        {
            get => _customValues ??= PdfCustomValues.Get(Catalog.Elements);
            set
            {
                EnsureNotYetSaved();
                if (value != null)
                    throw new ArgumentException("Only null is allowed to clear all custom values.");
                PdfCustomValues.Remove(Catalog.Elements);
                _customValues = null;
            }
        }

        PdfCustomValues? _customValues;

        /// <summary>
        /// Get the pages dictionary.
        /// </summary>
        public PdfPages Pages => _pages ??= Catalog.Pages;

        PdfPages? _pages; // Never changes if once created.

        /// <summary>
        /// Gets or sets a value specifying the page layout to be used when the document is opened.
        /// </summary>
        public PdfPageLayout PageLayout
        {
            get => Catalog.PageLayout;
            set
            {
                if (!CanModify)
                    throw new InvalidOperationException(PsMsgs.CannotModify);
                Catalog.PageLayout = value;
            }
        }

        /// <summary>
        /// Gets or sets a value specifying how the document should be displayed when opened.
        /// </summary>
        public PdfPageMode PageMode
        {
            get => Catalog.PageMode;
            set
            {
                if (!CanModify)
                    throw new InvalidOperationException(PsMsgs.CannotModify);
                Catalog.PageMode = value;
            }
        }

        /// <summary>
        /// Gets the viewer preferences of this document.
        /// </summary>
        public PdfViewerPreferences ViewerPreferences => Catalog.ViewerPreferences;

        /// <summary>
        /// Gets the root of the outline (or bookmark) tree.
        /// </summary>
        public PdfOutlineCollection Outlines => Catalog.Outlines;

        /// <summary>
        /// Get the AcroForm (interactive form) dictionary.
        /// </summary>
        [Obsolete("Use Catalog.GetAcroForm or Catalog.GetOrCreateAcroForm.")]
        public PdfForm AcroForm => Catalog.AcroForm;

        /// <summary>
        /// Gets or sets the default language of the document.
        /// </summary>
        public string Language
        {
            get => Catalog.Language;
            set => Catalog.Language = value;
        }

        /// <summary>
        /// Gets the security settings of this document.
        /// </summary>
        [Obsolete("Use SecurityManager instead.")]
        public PdfSecuritySettings SecuritySettings
            => field ??= new(this);

        /// <summary>
        /// Adds characters whose glyphs have to be embedded in the PDF file.
        /// By default, PDFsharp only embeds glyphs of a font that are used for drawing text
        /// on a page. With this function actually unused glyphs can be added. This is useful
        /// for PDF that can be modified or has text fields. So all characters that can be
        /// potentially used are available in the PDF document.
        /// </summary>
        /// <param name="font">The font whose glyph should be added.</param>
        /// <param name="chars">A string with all unicode characters that should be added.</param>
        public void AddCharacters(XFont font, string chars)
        {
            // Get or create PDF font with glyph encoding.
            var pdfFont = FontTable.GetOrCreateFont(font.GlyphTypeface, FontType.Type0Unicode);
            var codePoints = UnicodeHelper.Utf32FromString(chars);
            var otDescriptor = font.OtFontDescriptor;
            var codePointsWithGlyphIndices = otDescriptor.GlyphIndicesFromCodePoints(codePoints);
            pdfFont.AddChars(codePointsWithGlyphIndices);
        }

        /// <summary>
        /// Gets the document font table that holds all fonts used in the current document.
        /// </summary>
        internal PdfFontTable FontTable
            => _fontTable ??= new(this);

        PdfFontTable? _fontTable;

        /// <summary>
        /// Gets the document image table that holds all images used in the current document.
        /// </summary>
        internal PdfImageTable ImageTable
            => _imageTable ??= new(this);

        PdfImageTable? _imageTable;

        /// <summary>
        /// Gets the document form table that holds all form external objects used in the current document.
        /// </summary>
        internal PdfFormXObjectTable FormTable // TODO_OLD: Rename to ExternalDocumentTable.
            => _formTable ??= new(this);

        PdfFormXObjectTable? _formTable;

        /// <summary>
        /// Gets the document ExtGState table that holds all form state objects used in the current document.
        /// </summary>
        internal PdfExtGStateTable ExtGStateTable
            => _extGStateTable ??= new(this);

        PdfExtGStateTable? _extGStateTable;

        /// <summary>
        /// Gets the document PdfFontDescriptorCache that holds all PdfFontDescriptor objects used in the current document.
        /// </summary>
        internal PdfFontDescriptorCache PdfFontDescriptorCache
            => _pdfFontDescriptorCache ??= new(this);

        PdfFontDescriptorCache? _pdfFontDescriptorCache;

        /// <summary>
        /// Gets the PdfCatalog of the current document.
        /// </summary>
        public PdfCatalog Catalog
            => _catalog ??= Trailer.Root;

        PdfCatalog? _catalog; // never changes if once created

        /// <summary>
        /// Gets the PdfInternals object of this document, that grants access to some internal structures
        /// which are not part of the public interface of PdfDocument.
        /// </summary>
        public PdfDocumentInternals Internals
            => _internals ??= new PdfDocumentInternals(this);

        PdfDocumentInternals? _internals;

        //public MetadataManager Metadata
        //    => _metadataManager ??= new MetadataManager(this);

        //MetadataManager? _metadataManager;

        //public PdfAManager PdfA
        //    => _pdfAManager ??= new PdfAManager(this);

        //PdfAManager? _pdfAManager;

        //public EmbeddedFilesManager EmbeddedFiles
        //    => _embeddedFilesManager ??= new EmbeddedFilesManager(this);

        //EmbeddedFilesManager? _embeddedFilesManager;

        internal DocumentState State { get; set; }

        internal PdfDocumentOpenMode OpenMode { get; set; }

        internal MetadataManager? MetadataManager { get; set; }

        internal MetadataManager GetMetadataManager()
            => MetadataManager ?? MetadataManager.ForDocument(this);

        internal SecurityManager? SecurityManager { get; set; }

        internal SecurityManager GetSecurityManager()
            => SecurityManager ?? SecurityManager.ForDocument(this);

        internal DigitalSignatureManager? DigitalSignatureManager { get; set; }

        internal DigitalSignatureManager GetDigitalSignatureManager()
            => DigitalSignatureManager ?? DigitalSignatureManager.ForDocument(this);

        internal EmbeddedFilesManager? EmbeddedFilesManager { get; set; }

        internal EmbeddedFilesManager GetEmbeddedFilesManager()
            => EmbeddedFilesManager ?? EmbeddedFilesManager.ForDocument(this);

        internal PdfAManager? PdfAManager { get; set; }

        internal PdfAManager GetPdfAManager()
            => PdfAManager ??= PdfAManager.ForDocument(this);

        // ReSharper disable once InconsistentNaming
        internal UAManager? UAManager { get; set; }

        // ReSharper disable once InconsistentNaming
        internal UAManager GetUAManager()
            => UAManager ??= UAManager.ForDocument(this);

        internal DigitalSignatureHandler? DigitalSignatureHandler { get; set; }

        /// <summary>
        /// Creates a new page and adds it to this document.
        /// Depending on the IsMetric property of the current region the page size is set to 
        /// A4 or Letter respectively. If this size is not appropriate it should be changed before
        /// any drawing operations are performed on the page.
        /// </summary>
        public PdfPage AddPage()
        {
            EnsureNotYetSaved();

            if (!CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);
            return Catalog.Pages.Add();
        }

        /// <summary>
        /// Adds the specified page to this document. If the page is from an external document,
        /// it is imported to this document. In this case the returned page is not the same
        /// object as the specified one.
        /// </summary>
        public PdfPage AddPage(PdfPage page)
        {
            EnsureNotYetSaved();

            if (!CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);
            return Catalog.Pages.Add(page);
        }

        /// <summary>
        /// Creates a new page and inserts it in this document at the specified position.
        /// </summary>
        public PdfPage InsertPage(int index)
        {
            EnsureNotYetSaved();

            if (!CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);
            return Catalog.Pages.Insert(index);
        }

        /// <summary>
        /// Inserts the specified page in this document. If the page is from an external document,
        /// it is imported to this document. In this case the returned page is not the same
        /// object as the specified one.
        /// </summary>
        public PdfPage InsertPage(int index, PdfPage page)
        {
            EnsureNotYetSaved();

            if (!CanModify)
                throw new InvalidOperationException(PsMsgs.CannotModify);
            return Catalog.Pages.Insert(index, page);
        }

        /// <summary>
        /// Adds a named destination to the document.
        /// </summary>
        /// <param name="destinationName">The Named Destination’s name.</param>
        /// <param name="destinationPage">The page to navigate to.</param>
        /// <param name="parameters">The PdfNamedDestinationParameters defining the named destination’s parameters.</param>
        public void AddNamedDestination(string destinationName, int destinationPage,
            PdfNamedDestinationParameters parameters)
            => Internals.Catalog.Names.AddNamedDestination(destinationName, destinationPage, parameters);

        /// <summary>
        /// Adds an embedded file to the document.
        /// </summary>
        /// <param name="name">The name used to refer and to entitle the embedded file.</param>
        /// <param name="path">The path of the file to embed.</param>
        [Obsolete("Use EmbeddedFilesManager.ForDocument(document).Add(embeddedFileInfo)")]
        public void AddEmbeddedFile(string name, string path)
        {
            var stream = new FileStream(path, FileMode.Open);
            AddEmbeddedFile(name, stream);
        }

        /// <summary>
        /// This function is deprecated. TODO
        /// Adds an embedded file to the document.
        /// </summary>
        /// <param name="name">The name used to refer and to entitle the embedded file.</param>
        /// <param name="stream">The stream containing the file to embed.</param>
        [Obsolete("Use EmbeddedFilesManager.ForDocument(document).Add(embeddedFileInfo)")]
        public void AddEmbeddedFile(string name, Stream stream)
        {
            var length = (int)stream.Length;
            var bytes = new byte[length];
            var read = stream.Read(bytes, 0, length);
            if (read != length)
                throw new InvalidOperationException($"Try to read {length} bytes, but read {read} bytes.");

            var efi = new EmbeddedFileInfo
            {
                NamesKey = name,
                FileName = name,
                FileType = "",
                Description = "",
                CreationTime = DateTimeOffset.Now,
                ModificationTime = null,
                Data = bytes,
                AFRelationship = PdfAFRelationship.Unspecified
            };
            EmbeddedFilesManager.ForDocument(this).AddFile(efi);
        }

        /// <summary>
        /// Flattens a document (make the fields non-editable).
        /// </summary>
        [Obsolete("This function does nothing useful and was removed.")]
        public void Flatten()
            => throw new InvalidOperationException("This function does nothing useful and was removed.");

        /// <summary>
        /// TODO. Experimental, do no use.
        /// </summary>
        /// <param name="plugIn"></param>
        /// <exception cref="InvalidOperationException"></exception>
        internal void RegisterPlugIn(IPdfSharpPlugInV0 plugIn)
        {
            var key = plugIn.ID;
            if (_plugIns.TryGetValue(key, out var item))
            {
                if (ReferenceEquals(item, plugIn))
                    return;
                throw new InvalidOperationException("PlugIn with same ID already registered.");
            }

            _plugIns[key] = plugIn;
        }

        internal IPdfSharpPlugInV0? GetPlugIn(Guid id)
        {
            _plugIns.TryGetValue(id, out var plugIn);
            return plugIn;
        }

        readonly Dictionary<Guid, IPdfSharpPlugInV0> _plugIns = [];

        /// <summary>
        /// Gets the standard security handler and creates it, if not existing.
        /// </summary>
        [Obsolete("Use SecurityManager instead.")]
        public PdfStandardSecurityHandler SecurityHandler => SecurityManager.GetSecurityHandler(this);

        /// <summary>
        /// Gets the standard security handler, if existing and encryption is active.
        /// </summary>
        [Obsolete("Use SecurityManager instead.")]
        internal PdfStandardSecurityHandler? EffectiveSecurityHandler => SecurityManager.GetEffectiveSecurityHandler(this);

        internal PdfTrailer Trailer { get; set; } = null!;

        internal PdfCrossReferenceTable IrefTable { get; set; } = null!;

        internal Stream? OutStream { get; set; }

        // Imported Document.
        internal readonly Lexer? Lexer;

        internal DateTimeOffset CreationDate { get; }

        internal string DefaultProducer
        {
            get
            {
                if (field == null)
                {
                    // We set Producer if it is not yet set.
                    field = PdfSharpProductVersionInformation.Creator;
#if DEBUG
                    // Add OS suffix only in DEBUG build.
                    field += $" under {RuntimeInformation.OSDescription}";
#endif
                }
                return field;
            }
        }

        /// <summary>
        /// Occurs when the specified document is not used anymore for importing content.
        /// </summary>
        internal void OnExternalDocumentFinalized(PdfDocument.DocumentHandle handle)
        {
            //PdfDocument[] documents = tls.Documents;
            _tls?.DetachDocument(handle);

            _formTable?.DetachDocument(handle);
        }

        //internal static GlobalObjectTable Gob = new GlobalObjectTable();

#if true
        /// <summary>
        /// Gets the ThreadLocalStorage object. It is used for caching objects that should be created
        /// only once.
        /// </summary>
        internal static ThreadLocalStorage Tls => _tls ??= new ThreadLocalStorage();

        [ThreadStatic] static ThreadLocalStorage? _tls;
#endif

        [DebuggerDisplay("(ID={ID}, alive={IsAlive})")]
        internal class DocumentHandle(PdfDocument document)
        {
            public bool IsAlive => _weakRef.IsAlive;

            public PdfDocument? Target => _weakRef.Target as PdfDocument;

            readonly WeakReference _weakRef = new(document);

            public readonly string ID = document.Guid.ToString("B").ToUpper();
            
            public override bool Equals(object? obj)
            {
                if (obj is DocumentHandle handle)
                    return ID == handle.ID;
                return false;
            }

            public override int GetHashCode() => ID.GetHashCode();

            public static bool operator ==(DocumentHandle? left, DocumentHandle? right)
            {
                if (left is null)
                    return right is null;
                return left.Equals(right);
            }

            public static bool operator !=(DocumentHandle? left, DocumentHandle? right)
                => !(left == right);
        }

        internal void EnsureNotYetSaved()
        {
            if ((State & DocumentState.Saved) == 0)
                return;

            var message = "The document was already saved and cannot be modified anymore. " +
                          "Saving a document converts its in-memory representation into a PDF file or stream. " +
                          "This can only be done once. " +
                          "After that process the in-memory representation is outdated and protected against further modification.";
            throw new InvalidOperationException(message);
        }

        internal void EnsureNotDisposed()
        {
            // TODO
        }

        //  TODO: No internal fields anymore.
        // /*internal*/
        // DocumentState _state;
        // /*internal*/
        // PdfDocumentOpenMode _openMode;
        // /*internal*/
        // MetadataManager? _metadataManager;
        // /*internal*/
        // EmbeddedFilesManager? _embeddedFilesManager;
        // /*internal*/
        // PdfAManager? _pdfAManager;
        // /*internal*/
        // UAManager? _uaManager;
        // /*internal*/
        // DigitalSignatureHandler? _digitalSignatureHandler;
    }
}
