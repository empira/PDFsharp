// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Internal;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Security.Encryption;
using PdfSharp.Pdf.Signatures;

namespace PdfSharp.Pdf.Security
{
    /// <summary>
    /// Represents the standard PDF security handler.
    /// </summary>
    public sealed class PdfStandardSecurityHandler : PdfSecurityHandler
    {
        internal PdfStandardSecurityHandler(PdfDocument document) : base(document)
        { }

        /// <summary>
        /// Initializes a new instance of this class using the elements of the specified dictionary.
        /// After this type transformation the specified dictionary is dead and cannot be used anymore.
        /// </summary>
        internal PdfStandardSecurityHandler(PdfDictionary dict) : base(dict)
        { }

        void EnsureEncryptionIsSet()
        {
            if (_encryption == null)
                SetDefaultEncryption();
        }

        void SetDefaultEncryption()
        {
            SetEncryptionToV4UsingAES(); // Initialize with the most recent encryption method not requiring PDF 2.0.
        }

        /// <summary>
        /// Do not encrypt the PDF file. Resets the user and owner password.
        /// </summary>
        public void SetEncryptionToNoneAndResetPasswords()
        {
            _userPassword = "";
            _ownerPassword = "";
            _encryption = null;
        }

        /// <summary>
        /// Set the encryption according to the given DefaultEncryption.
        /// Allows setting the encryption automized using one single parameter.
        /// </summary>
        [Obsolete("Use SetEncryption(PdfDefaultEncryption encryption) instead.")]
        public void SetEncryption(DefaultEncryption encryption) => SetEncryption((PdfDefaultEncryption)encryption);

        /// <summary>
        /// Set the encryption according to the given PdfDefaultEncryption.
        /// Allows setting the encryption automized using one single parameter.
        /// </summary>
        public void SetEncryption(PdfDefaultEncryption encryption)
        {
            switch (encryption)
            {
                case PdfDefaultEncryption.None:
                    SetEncryptionToNoneAndResetPasswords();
                    break;

                case PdfDefaultEncryption.Default:
                    SetDefaultEncryption();
                    break;

                case PdfDefaultEncryption.V1:
                    SetEncryptionToV1();
                    break;

                case PdfDefaultEncryption.V2With40Bits:
                    SetEncryptionToV2();
                    break;

                case PdfDefaultEncryption.V2With128Bits:
                    SetEncryptionToV2With128Bits();
                    break;

                case PdfDefaultEncryption.V4UsingRC4:
                    SetEncryptionToV4UsingRC4();
                    break;

                case PdfDefaultEncryption.V4UsingAES:
                    SetEncryptionToV4UsingAES();
                    break;

                case PdfDefaultEncryption.V5:
                    SetEncryptionToV5();
                    break;
            }
        }

        /// <summary>
        /// Encrypt with Version 1 (RC4 and a file encryption key length of 40 bits).
        /// </summary>

        public void SetEncryptionToV1()
        {
            SetEncryptionFieldToV1To4().SetEncryptionToV1();
        }

        /// <summary>
        /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4).
        /// </summary>
        /// <param name="length">The file encryption key length - a multiple of 8 from 40 to 128 bit.</param>
        public void SetEncryptionToV2(int length = 40)
        {
            // There is a specific problem with Microsoft Edge and encryption version 2.
            // If the PDF is saved with an owner AND a user password with version 2 and 40 bit key length, the new PDF viewer of Edge 143.0.3650.96 is not
            // able to open the file with the owner password. For a key length of 48 bit it’s the same.
            // All other encryption versions work correctly in Edge, so use a newer encryption version or SetEncryptionToV2With128Bits() if version 2 is required.
            SetEncryptionFieldToV1To4().SetEncryptionToV2(length);
        }

        /// <summary>
        /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4) with a file encryption key length of 128 bits.
        /// This was the default encryption in PDFsharp 1.5.
        /// </summary>
        public void SetEncryptionToV2With128Bits()
        {
            SetEncryptionFieldToV1To4().SetEncryptionToV2(128);
        }

        /// <summary>
        /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using RC4.
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        // ReSharper disable once InconsistentNaming
        public void SetEncryptionToV4UsingRC4(bool encryptMetadata = true)
        {
            SetEncryptionFieldToV1To4().SetEncryptionToV4UsingRC4(encryptMetadata);
        }

        /// <summary>
        /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using AES (PDF 1.6).
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        public void SetEncryptionToV4UsingAES(bool encryptMetadata = true)
        {
            SetEncryptionFieldToV1To4().SetEncryptionToV4UsingAES(encryptMetadata);
        }

        /// <summary>
        /// Encrypt with Version 5 (AES and a file encryption key length of 256 bits using a crypt filter, PDF 2.0).
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        public void SetEncryptionToV5(bool encryptMetadata = true)
        {
            SetEncryptionFieldToV5().Initialize(encryptMetadata);
        }

        PdfEncryptionV1To4 SetEncryptionFieldToV1To4()
        {
            // If necessary, set _encryption to a new PdfEncryptionV1To4.
            if (_encryption is not PdfEncryptionV1To4 encryption1To4)
                _encryption = encryption1To4 = new PdfEncryptionV1To4(this);

            return encryption1To4;
        }
        PdfEncryptionV5 SetEncryptionFieldToV5()
        {
            // If necessary, set _encryption to a new PdfEncryptionV5.
            if (_encryption is not PdfEncryptionV5 encryption5)
                _encryption = encryption5 = new PdfEncryptionV5(this);

            return encryption5;
        }

        /// <summary>
        /// A human-readable string to display the used encryption method.
        /// The Version number is followed by brackets containing the valid settings for that encryption
        /// (revision, algorithms, key length range, [minimum PDF version]).
        /// The actual settings are displayed afterward
        /// (revision, [algorithm], key length, [don’t encrypt metadata]).
        /// </summary>
        public string EncryptionTypeString
        {
            get
            {
                if (!IsEncrypted)
                    return "None";
                
                // Longest valid value:    V4 (R4_RC4/AES_128bit_PDF1.5) R4 AES 128bit no_meta
                // Longest invalid values: V4 (R4_RC4/AES_128bit_PDF1.5) R?? invalid 128bit no_meta
                //                         V3 (non-conforming R3_40-128bit_PDF1.4) R4 128bit

                var version = _encryption!.VersionValue;

                // Build the definitionStr with the valid revision, algorithm, key length and minimum PDF version for the given encryption version.
                var definitionStr = version switch
                {
                    0 => "non-conforming",
                    1 => "R2/3_RC4_40bit",
                    2 => "R3_RC4_40-128bit_PDF1.4",
                    3 => "non-conforming R3_40-128bit_PDF1.4",
                    4 => "R4_RC4/AES_128bit_PDF1.5",
                    5 => "R6_AES_256bit_PDF2.0",
                    _ => "invalid"
                };

                // Display actual version value, the definition for that version and the actual revision value.
                var result = $"V{DisplayNullableInt(version)} ({definitionStr}), R{DisplayNullableInt(_encryption.RevisionValue)}";

                // For version 4 append the actual used algorithm.
                if (version == 4)
                {
                    var cryptFilter = GetOrAddStandardCryptFilter();
                    var cryptFilterMethod = cryptFilter.GetCryptFilterMethod();

                    var algorithmStr = cryptFilterMethod switch
                    {
                        PdfCryptFilter.CryptFilterMethod.V2 => "RC4",
                        PdfCryptFilter.CryptFilterMethod.AESV2 => "AES",
                        _ => "invalid"
                    };

                    result += $", {algorithmStr}";
                }

                // Append the actual key length.
                result += $", {_encryption.LengthValue}bit";

                // For version 4 and 5 append "no_meta" if the metadata shall not be encrypted.
                if (version is 4 or 5 && !_encryption.EncryptMetadata)
                    result += ", no_meta";

                return result;

                string DisplayNullableInt(int? value)
                {
                    return value.HasValue ? value.Value.ToString(CultureInfo.InvariantCulture) : "??";
                }
            }
        }

        /// <summary>
        /// Returns this SecurityHandler, if it shall be written to PDF (if an encryption is chosen).
        /// </summary>
        internal PdfStandardSecurityHandler? GetIfEncryptionIsActive() => IsEncrypted ? this : null;

        bool IsEncrypted => _encryption != null; 
        
        /// <summary>
        /// Indicates that the encryption of an opened document shall not be changed.
        /// </summary>
        public bool DoNotResetEncryption { get; set; }

        /// <summary>
        /// Sets the user password of the document.
        /// </summary>
        public string UserPassword
        {
            internal get => _userPassword;
            set
            {
                EnsureEncryptionIsSet();
                _userPassword = value;
            }
        }
        string _userPassword = "";

        /// <summary>
        /// Sets the owner password of the document.
        /// </summary>
        public string OwnerPassword
        {
            internal get => _ownerPassword;
            set
            {
                EnsureEncryptionIsSet();
                _ownerPassword = value;
            }
        }

        string _ownerPassword = "";

        /// <summary>
        /// Gets or sets the user access permission represented as an unsigned 32-bit integer in the P key.
        /// </summary>
        internal PdfUserAccessPermission Permissions
        {
            get
            {
                var permissions = (PdfUserAccessPermission)Elements.GetUnsignedInteger(Keys.P);
                if (permissions == 0)
                    permissions = PdfUserAccessPermission.PermitAll;
                return permissions;
            }
            set => Elements.SetInteger(Keys.P, (int)value);
        }

        /// <summary>
        /// Gets the PermissionsValue with some corrections that shall be done for saving.
        /// </summary>
        internal uint GetCorrectedPermissionsValue()
        {
            var permissionsValue = (uint)Permissions;

            // Correct permission bits.
            permissionsValue &= 0xfffffffc; // 1... 1111 1111 1100 - Bit 1 & 2 must be 0.
#if true  // TODO clean up
            //permissionsValue |= 0x000002c0; // 0... 0010 1100 0000 - Bit 7 & 8 must be 1. Also, Bit 10 is no longer used and shall be always set to 1.
            // Top-most bit not correct, but can also be read with PDFsharp up to 6.1.0.
            permissionsValue |= 0x7ffff2c0; // 01.. 1110 1100 0000 - Bit 7 & 8 & 13 through 32 must be 1. Also, Bit 10 is no longer used and shall be always set to 1.
#else
            // Include this later as files can not be read with PDFsharp up to 6.1.0.
            permissionsValue |= 0xfffff2c0; // 1... 1110 1100 0000 - Bit 7 & 8 & 13 through 32 must be 1. Also, Bit 10 is no longer used and shall be always set to 1.
#endif
            return permissionsValue;
        }

        /// <summary>
        /// Has to be called if an indirect PdfObject is entered for encryption/decryption.
        /// </summary>
        internal void EnterObject(PdfObjectID id)
        {
            GetEncryption().EnterObject(id);
        }

        /// <summary>
        /// Should be called if a PdfObject is leaved from encryption/decryption.
        /// </summary>
        internal void LeaveObject()
        {
            GetEncryption().LeaveObject();
        }

        /// <summary>
        /// Returns true, if pdfObject is a SecurityHandler used in any PdfTrailer.
        /// </summary>
        bool IsSecurityHandler(PdfObject pdfObject)
        {
            if (pdfObject is not PdfDictionary pdfDictionary)
                return false;

            // Incrementally updated PDFs contain multiple trailers. Check the SecurityHandler of each one.
            var currentTrailer = Document.Trailer;
            while (currentTrailer != null)
            {
                // Read the raw reference instead of currentTrailer.SecurityHandler: that property uses
                // VCF.CreateIndirect, so it adds an empty /Encrypt dictionary to trailers that have none and
                // transforms an existing entry into a PdfStandardSecurityHandler. Damaged files whose
                // /Encrypt does not point to a dictionary - e.g. an incremental update that left the entry
                // behind as a null object - make that transformation throw while objects are still being read.
                var encryptReference = currentTrailer.Elements.GetReference(PdfTrailer.Keys.Encrypt);

                // Compare the object ID, as the trailer may already hold the dictionary converted to
                // PdfStandardSecurityHandler, while document.IrefTable.AllReferences still references the
                // original PdfDictionary.
                if (encryptReference != null && pdfDictionary.Reference?.ObjectID == encryptReference.ObjectID)
                    return true;

                currentTrailer = currentTrailer.PreviousTrailer;
            }

            return false;
        }

        /// <summary>
        /// Decrypts an indirect PdfObject.
        /// </summary>
        public void DecryptObject(PdfObject value)
        {
            // PdfStandardSecurityHandler itself is not encrypted.
            if (IsSecurityHandler(value))
                return;

            // Cross-reference streams are not encrypted.
            if (value is PdfCrossReferenceStream)
                return;

            Debug.Assert(value.Reference != null);

            EnterObject(value.ObjectID);

            switch (value)
            {
                case PdfDictionary vDict:
                    DecryptDictionary(vDict);
                    break;

                case PdfArray vArray:
                    DecryptArray(vArray);
                    break;

                case PdfStringObject vStr:
                    DecryptString(vStr);
                    break;
            }

            LeaveObject();
        }

        /// <summary>
        /// Decrypts a dictionary.
        /// </summary>
        void DecryptDictionary(PdfDictionary dict)
        {
            var elementsToDecrypt = GetElementsToDecrypt(dict);

            foreach (var item in elementsToDecrypt)
            {
                switch (item.Value)
                {
                    case PdfString vStr:
                        DecryptString(vStr);
                        break;

                    case PdfDictionary vDict:
                        DecryptDictionary(vDict);
                        break;

                    case PdfArray vArray:
                        DecryptArray(vArray);
                        break;
                }
            }
            if (dict.Stream != null!)
            {
                var bytes = dict.Stream.Value;
                if (bytes.Length != 0)
                {
                    DecryptStream(ref bytes, dict);
                    dict.Stream.Value = bytes;
                }
            }
        }

        IEnumerable<KeyValuePair<string, PdfItem>> GetElementsToDecrypt(PdfDictionary dict)
        {
            var elements = dict.Elements;

            // According to PDF Reference 2.0, hexadecimal strings in the /Contents key of a signature dictionary shall not be encrypted (and so shall not decrypted).

            // However, it’s hard to identify a signature dictionary, as the /Type key is optional. You could identify it by being the dictionary referenced via /V key
            // of a signature field, which itself could be identified by its /FT key set to /Sig. But as decryption is done while reading all indirect objects, the
            // relationship between the signature field and the signature dictionary isn’t modelled yet.
            // But due to the following specifications of PDF Reference 2.0, /Contents key must only be excluded from decryption, if /ByteRange key is present, which is
            // a unique key, we can use for identification:
            // - 7.6.2 Application of encryption: "Encryption applies to all strings and streams in the document's PDF file, with the following exceptions: [...]
            //   Any hexadecimal strings representing the value of the Contents key in a Signature dictionary"
            // - Table 255 — Entries in a signature dictionary:
            //   - "ByteRange - array - [...] When a byte range digest is present, all values in the signature dictionary shall be direct objects.
            //   - "Contents - byte string - (Required) The signature value. When ByteRange is present, the value shall be a hexadecimal string (see 7.3.4.3, "Hexadecimal strings")
            //     representing the value of the byte range digest."

            // So checking for /ByteRange and /Contents keys is sufficient to identify the constellation, where /Contents key must not be decrypted.
            var isSignatureDictWithHexByteRange = elements.ContainsKey(PdfSignature.Keys.ByteRange) && elements.ContainsKey(PdfSignature.Keys.Contents);
            if (isSignatureDictWithHexByteRange)
                return elements.Where(x => x.Key != PdfSignature.Keys.Contents);

            // For all other cases, all elements of the dictionary shall be processed.
            return elements;
        }

        /// <summary>
        /// Decrypts an array.
        /// </summary>
        void DecryptArray(PdfArray array)
        {
            var count = array.Elements.Count;
            for (var idx = 0; idx < count; idx++)
            {
                var item = array.Elements[idx];

                switch (item)
                {
                    case PdfString vStr:
                        DecryptString(vStr);
                        break;

                    case PdfDictionary vDict:
                        DecryptDictionary(vDict);
                        break;

                    case PdfArray vArray:
                        DecryptArray(vArray);
                        break;
                }
            }
        }

        /// <summary>
        /// Decrypts a string.
        /// </summary>
        void DecryptString(PdfStringObject value)
        {
            if (value.Length == 0)
                return;

            var bytes = value.GetRawBytes();
            DecryptString(ref bytes);
            value.SetRawBytes(bytes);

        }

        /// <summary>
        /// Decrypts a string.
        /// </summary>
        void DecryptString(PdfString value)
        {
            if (value.Length == 0)
                return;

            var bytes = value.GetRawBytes();
            DecryptString(ref bytes);
            value.SetRawBytes(bytes);
        }

        /// <summary>
        /// Encrypts a string.
        /// </summary>
        /// <param name="bytes">The byte representation of the string.</param>
        internal void EncryptString(ref byte[] bytes)
        {
            if (bytes.Length == 0)
                return;

            if (VersionSupportsCryptFilter())
            {
                var cryptFilter = _defaultCryptFilterStrings;
                if (cryptFilter is not null)
                {
                    if (cryptFilter.EncryptForEnteredObject(ref bytes))
                        return;
                }
            }

            GetEncryption().EncryptForEnteredObject(ref bytes);
        }

        /// <summary>
        /// Decrypts a string.
        /// </summary>
        /// <param name="bytes">The byte representation of the string.</param>
        internal void DecryptString(ref byte[] bytes)
        {
            if (bytes.Length == 0)
                return;

            if (VersionSupportsCryptFilter())
            {
                var cryptFilter = _defaultCryptFilterStrings;
                if (cryptFilter is not null)
                {
                    if (cryptFilter.DecryptForEnteredObject(ref bytes))
                        return;
                }
            }

            GetEncryption().DecryptForEnteredObject(ref bytes);
        }

        /// <summary>
        /// Encrypts a stream.
        /// </summary>
        /// <param name="bytes">The byte representation of the stream.</param>
        /// <param name="dictionary">The PdfDictionary holding the stream.</param>
        internal void EncryptStream(ref byte[] bytes, PdfDictionary dictionary)
        {
            if (bytes.Length == 0)
                return;

            if (VersionSupportsCryptFilter())
            {
                var cryptFilter = GetCryptFilter(dictionary);
                if (cryptFilter is not null)
                {
                    if (cryptFilter.EncryptForEnteredObject(ref bytes))
                        return;
                }
            }

            GetEncryption().EncryptForEnteredObject(ref bytes);
        }

        /// <summary>
        /// Decrypts a stream.
        /// </summary>
        /// <param name="bytes">The byte representation of the stream.</param>
        /// <param name="dictionary">The PdfDictionary holding the stream.</param>
        internal void DecryptStream(ref byte[] bytes, PdfDictionary dictionary)
        {
            if (bytes.Length == 0)
                return;

            if (VersionSupportsCryptFilter())
            {
                var cryptFilter = GetCryptFilter(dictionary);
                if (cryptFilter is not null)
                {
                    if (cryptFilter.DecryptForEnteredObject(ref bytes))
                        return;
                }
            }

            GetEncryption().DecryptForEnteredObject(ref bytes);
        }

        /// <summary>
        /// Does all necessary initialization for reading and decrypting the document with this security handler.
        /// </summary>
        internal void PrepareForReading()
        {
            var filterValue = Elements.GetName(PdfSecurityHandler.Keys.Filter);
            if (filterValue != "/Standard")
                throw TH.PdfReaderException_UnknownEncryption();

            // Encryption to use for reading the file depends on the version value.
            var versionValue = Elements.GetInteger(PdfSecurityHandler.Keys.V);
            if (PdfEncryptionV1To4.IsVersionSupported(versionValue))
                SetEncryptionFieldToV1To4();
            else if (PdfEncryptionV5.IsVersionSupported(versionValue))
                SetEncryptionFieldToV5();
            else
                throw TH.PdfReaderException_UnknownEncryption();

            GetEncryption().InitializeFromLoadedSecurityHandler();

            // Load, initialize and prepare crypt filters.
            LoadCryptFilters(true);
            if (_loadedCryptFilters is not null)
            {
                foreach (var cryptFilter in _loadedCryptFilters.Values)
                    cryptFilter.PrepareForProcessing();
            }
        }

        /// <summary>
        /// Does all necessary initialization for encrypting and writing the document with this security handler.
        /// </summary>
        internal void PrepareForWriting()
        {
            // Return if encryption shall be left unchanged.
            if (DoNotResetEncryption)
                return;

            Elements[PdfSecurityHandler.Keys.Filter] = new PdfName("/Standard");

            GetEncryption().PrepareEncryptionForSaving(UserPassword, OwnerPassword);

            // Load and prepare crypt filters.
            LoadCryptFilters(false);
            if (_loadedCryptFilters is not null)
            {
                foreach (var cryptFilter in _loadedCryptFilters.Values)
                    cryptFilter.PrepareForProcessing();
            }
        }

        /// <summary>
        /// Checks the password.
        /// </summary>
        /// <param name="inputPassword">Password or null if no password is provided.</param>
        internal PasswordValidity ValidatePassword(string? inputPassword)
        {
            inputPassword ??= "";

            var passwordValidity = GetEncryption().ValidatePassword(inputPassword);
            SecurityManager.ForDocument(Document).DocumentPasswordValidity = passwordValidity;

            return passwordValidity;
        }

        internal override void WriteObject(PdfWriter writer)
        {
            // Don’t encrypt myself.
            var effectiveSecurityHandler = writer.EffectiveSecurityHandler;
            writer.EffectiveSecurityHandler = null;
            base.WriteObject(writer);
            writer.EffectiveSecurityHandler = effectiveSecurityHandler;
        }

        /// <summary>
        /// Gets the encryption (not nullable). Use this in cases where the encryption must be set.
        /// </summary>
        internal PdfEncryptionBase GetEncryption()
        {
            if (_encryption == null)
                throw TH.InvalidOperationException_NoEncryptionSet();

            return _encryption;
        }
        PdfEncryptionBase? _encryption;

        #region CryptFilters
        bool VersionSupportsCryptFilter()
        {
            return GetEncryption().VersionValue is 4 or 5;
        }

        void EnsureCryptFiltersAreSupported()
        {
            if (!VersionSupportsCryptFilter())
                throw TH.InvalidOperationException_CryptFiltersNotSupportedForChosenEncryptionVersion();
        }

        bool VersionNeedsCryptFilter()
        {
            return VersionSupportsCryptFilter();
        }

        void EnsureCryptFiltersAreNotNeeded()
        {
            if (VersionNeedsCryptFilter())
                throw TH.InvalidOperationException_CryptFiltersNeededForChosenEncryptionVersion();
        }

        /// <summary>
        /// Removes all crypt filters from the document.
        /// </summary>
        public void RemoveCryptFilters()
        {
            RemoveCryptFilters(false);
        }

        void RemoveCryptFilters(bool force)
        {
            if (!force)
                EnsureCryptFiltersAreNotNeeded();

            Elements.Remove(PdfSecurityHandler.Keys.CF);
            Elements.Remove(PdfSecurityHandler.Keys.StmF);
            Elements.Remove(PdfSecurityHandler.Keys.StrF);
            Elements.Remove(PdfSecurityHandler.Keys.EFF);

            ResetCryptFilterEntriesInAllElements();
        }

        /// <summary>
        /// Creates a crypt filter belonging to standard security handler.
        /// </summary>
        public PdfCryptFilter CreateCryptFilter()
        {
            return new PdfCryptFilter(this);
        }

        /// <summary>
        /// Returns the StdCF as it shall be used in encryption version 4 and 5.
        /// If not yet existing, it is created regarding the asDefaultIfNew parameter, which will set StdCF as default for streams, strings, and embedded file streams.
        /// </summary>
        /// <param name="asDefaultIfNew">If true and the crypt filter is newly created, the crypt filter is referred to as default for any strings, and streams in StmF, StrF and EFF keys.</param>
        public PdfCryptFilter GetOrAddStandardCryptFilter(bool asDefaultIfNew = true)
        {
            EnsureCryptFiltersAreSupported();

            var pdfCryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);
            var standardCryptFilter = pdfCryptFilters?.GetCryptFilter(CryptFilterConstants.StandardFilterName);

            if (standardCryptFilter is null)
            {
                standardCryptFilter = CreateCryptFilter();
                AddCryptFilter(CryptFilterConstants.StandardFilterName, standardCryptFilter, asDefaultIfNew);
            }

            return standardCryptFilter;
        }

        /// <summary>
        /// Adds a crypt filter to the document.
        /// </summary>
        /// <param name="name">The name to identify the crypt filter.</param>
        /// <param name="cryptFilter">The crypt filter.</param>
        /// <param name="asDefault">If true, the crypt filter is referred to as default for any strings and streams in StmF, StrF and EFF keys.</param>
        public void AddCryptFilter(string name, PdfCryptFilter cryptFilter, bool asDefault = false)
        {
            EnsureCryptFiltersAreSupported();

            // If necessary, create cryptFilters PdfDictionary.
            var pdfCryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);
            if (pdfCryptFilters is null)
            {
                pdfCryptFilters = new PdfCryptFilters();
                Elements.SetObject(PdfSecurityHandler.Keys.CF, pdfCryptFilters);
            }

            // Add CryptFilter.
            pdfCryptFilters.AddCryptFilter(name, cryptFilter);

            // Set CryptFilter as default for streams, strings, and embedded file streams, if desired.
            if (asDefault)
                SetCryptFilterAsDefault(name);
        }

        /// <summary>
        /// Encrypts embedded file streams only by setting a crypt filter only in the security handler’s EFF key and
        /// setting the crypt filter’s AuthEvent Key to /EFOpen, in order authenticate embedded file streams when accessing the embedded file.
        /// </summary>
        public void EncryptEmbeddedFileStreamsOnly()
        {
#if true
            throw TH.NotImplementedException_EncryptEmbeddedFileStreamsOnlyCurrentlyShutOff();
#else
            // TODO_OLD: Find and fix error in order to produce files readable by common PDF readers. When done enable SecurityTests.Test_OnlyEmbeddedFileStreamEncrypted().

            if (!VersionSupportsCryptFilter())
                throw TH.InvalidOperationException_InvalidVersionForEncryptEmbeddedFilesOnly();

            var pdfCryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);
            var defaultCryptFilter = pdfCryptFilters?.GetCryptFilter(CryptFilterConstants.StandardFilterName);

            if (defaultCryptFilter is null)
                throw TH.InvalidOperationException_MissingDefaultCryptFilter(CryptFilterConstants.StandardFilterName);

            defaultCryptFilter.SetAuthEventForEmbeddedFiles();

            SetCryptFilterAsDefaultForStreams(null);
            SetCryptFilterAsDefaultForStrings(null);
            SetCryptFilterAsDefaultForEmbeddedFileStreams(CryptFilterConstants.StandardFilterName);
#endif
        }

        /// <summary>
        /// Sets the given crypt filter as default for streams, strings, and embedded streams.
        /// The crypt filter must be manually added crypt filter, "Identity" or null to remove the StmF, StrF and EFF key.
        /// </summary>
        public void SetCryptFilterAsDefault(string? name)
        {
            SetCryptFilterAsDefaultForStreams(name);
            SetCryptFilterAsDefaultForStrings(name);
            SetCryptFilterAsDefaultForEmbeddedFileStreams(null); // If not present, default for streams is used.
        }

        /// <summary>
        /// Sets the given crypt filter as default for streams.
        /// The crypt filter must be manually added crypt filter, "Identity" or null to remove the StmF key.
        /// </summary>
        public void SetCryptFilterAsDefaultForStreams(string? name)
        {
            SetCryptFilterAsDefaultInternal(PdfSecurityHandler.Keys.StmF, name);
        }

        /// <summary>
        /// Sets the given crypt filter as default for strings.
        /// The crypt filter must be manually added crypt filter, "Identity" or null to remove the StrF key.
        /// </summary>
        public void SetCryptFilterAsDefaultForStrings(string? name)
        {
            SetCryptFilterAsDefaultInternal(PdfSecurityHandler.Keys.StrF, name);
        }

        /// <summary>
        /// Sets the given crypt filter as default for embedded file streams.
        /// The crypt filter must be manually added crypt filter, "Identity" or null to remove the EFF key.
        /// </summary>
        public void SetCryptFilterAsDefaultForEmbeddedFileStreams(string? name)
        {
            SetCryptFilterAsDefaultInternal(PdfSecurityHandler.Keys.EFF, name);
        }

        void SetCryptFilterAsDefaultInternal(string key, string? name)
        {
            EnsureCryptFiltersAreSupported();

            if (name is null)
            {
                Elements.Remove(key);
                return;
            }

            if (name != Name.RemoveSlash(CryptFilterConstants.IdentityFilterValue))
            {
                var pdfCryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);
                if (pdfCryptFilters?.GetCryptFilter(name) is null)
                    throw TH.ArgumentException_UnknownCryptFilterSetToDefault();
            }

            Elements.SetName(key, name);
        }

        void LoadCryptFilters(bool initializeCryptFilters)
        {
            var pdfCryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);

            if (!VersionSupportsCryptFilter() || pdfCryptFilters is null || pdfCryptFilters.IsEmpty())
            {
                _loadedCryptFilters = null;
                _defaultCryptFilterStreams = null;
                _defaultCryptFilterStrings = null;
                _defaultCryptFilterEmbeddedFileStreams = null;
                return;
            }

            _loadedCryptFilters = pdfCryptFilters.GetCryptFiltersAsDictionary();
            if (initializeCryptFilters)
            {
                foreach (var loadedCryptFilter in _loadedCryptFilters)
                    loadedCryptFilter.Value.Initialize(this);
            }

            _defaultCryptFilterStreams = GetDefaultCryptFilter(Name.RemoveSlash(Elements.GetName(PdfSecurityHandler.Keys.StmF)));
            _defaultCryptFilterStrings = GetDefaultCryptFilter(Name.RemoveSlash(Elements.GetName(PdfSecurityHandler.Keys.StrF)));
            _defaultCryptFilterEmbeddedFileStreams = GetDefaultCryptFilter(Name.RemoveSlash(Elements.GetName(PdfSecurityHandler.Keys.EFF)), _defaultCryptFilterStreams);
        }

        CryptFilterBase GetDefaultCryptFilter(string cryptFilterName)
        {
            return GetDefaultCryptFilter(cryptFilterName, IdentityCryptFilter.Instance);
        }

        CryptFilterBase GetDefaultCryptFilter(string cryptFilterName, CryptFilterBase @default)
        {
            if (cryptFilterName == Name.RemoveSlash(CryptFilterConstants.IdentityFilterValue))
                return IdentityCryptFilter.Instance;

            if (string.IsNullOrEmpty(cryptFilterName))
                return @default;

            var cryptFilter = _loadedCryptFilters?[cryptFilterName];

            if (cryptFilter is null)
                throw TH.ArgumentException_UnknownCryptFilter();

            return cryptFilter;
        }

        /// <summary>
        /// Resets the explicitly set crypt filter of a dictionary.
        /// </summary>
        public void ResetCryptFilter(PdfDictionary dictionary)
        {
            dictionary.Elements.ArrayOrSingleItem.Remove<PdfName>(PdfStream.Keys.Filter, CryptFilterConstants.FilterValue);
            dictionary.Elements.ArrayOrSingleItem.Remove(PdfStream.Keys.DecodeParms, CryptFilterConstants.DecodeParmsPredicate);
        }

        void ResetCryptFilterEntriesInAllElements()
        {
            foreach (var iref in Document.IrefTable.AllReferences)
            {
                var pdfObject = iref.Value;
                if (pdfObject is not PdfDictionary dictionary)
                    continue;

                ResetCryptFilter(dictionary);
            }
        }

        /// <summary>
        /// Sets the dictionary’s explicitly set crypt filter to the Identity crypt filter.
        /// </summary>
        public void SetIdentityCryptFilter(PdfDictionary dictionary)
        {
            SetCryptFilter(dictionary, CryptFilterConstants.IdentityFilterValue);
        }

        /// <summary>
        /// Sets the dictionary’s explicitly set crypt filter to the desired crypt filter.
        /// </summary>
        public void SetCryptFilter(PdfDictionary dictionary, string cryptFilterName)
        {
            ResetCryptFilter(dictionary);

            EnsureCryptFiltersAreSupported();

            if (Name.MakeName(cryptFilterName) != CryptFilterConstants.IdentityFilterValue)
            {
                var cryptFilters = (PdfCryptFilters?)Elements.GetValue(PdfSecurityHandler.Keys.CF);
                if (cryptFilters?.GetCryptFilter(cryptFilterName) is null)
                    throw TH.ArgumentException_UnknownCryptFilter();
            }

            dictionary.Elements.ArrayOrSingleItem.Add(PdfStream.Keys.Filter, new PdfName(CryptFilterConstants.FilterValue), true);

            var decodeParams = new PdfDictionary(dictionary.Document);
            decodeParams.Elements.SetName(CryptFilterConstants.DecodeParmsTypeKey, CryptFilterConstants.DecodeParmsTypeValue);
            decodeParams.Elements.SetName(CryptFilterConstants.DecodeParmsNameKey, cryptFilterName);

            dictionary.Elements.ArrayOrSingleItem.Add(PdfStream.Keys.DecodeParms, decodeParams);
        }

        /// <summary>
        /// Gets the crypt filter that shall be used to decrypt or encrypt the dictionary.
        /// </summary>
        public CryptFilterBase? GetCryptFilter(PdfDictionary dictionary)
        {
            // The cross-reference stream shall not be encrypted. See Reference PDF 2.0: 7.5.8.2  Cross-reference stream dictionary / Page 80.
            var type = dictionary.Elements.GetName(PdfCrossReferenceStream.Keys.Type);
            if (type == "/XRef")
                return IdentityCryptFilter.Instance;

            // If a crypt filter is set for this PdfDictionary, try to return the desired crypt filter.
            var filters = dictionary.Elements.ArrayOrSingleItem.GetAll(PdfStream.Keys.Filter).ToList();
            // ReSharper disable once SuspiciousTypeConversion.Global
            var cryptFilterValue = filters.OfType<PdfName>().FirstOrDefault(x => x.Equals(CryptFilterConstants.FilterValue));
            if (cryptFilterValue is not null)
            {
                // Try to return crypt filter declared in corresponding DecodeParms.
                var filterIndex = filters.IndexOf(cryptFilterValue);
                var decodeParms = dictionary.Elements.ArrayOrSingleItem.GetAll(PdfStream.Keys.DecodeParms).ToList();
                var filterDecodeParms = filterIndex < decodeParms.Count ? decodeParms[filterIndex] : null;

                if (filterDecodeParms is PdfDictionary filterDecodeParmsDict)
                {
                    var decodeParmsType = filterDecodeParmsDict.Elements.GetName(CryptFilterConstants.DecodeParmsTypeKey);
                    if (decodeParmsType == CryptFilterConstants.DecodeParmsTypeValue)
                    {
                        var cryptFilterNameValue = filterDecodeParmsDict.Elements.GetName(CryptFilterConstants.DecodeParmsNameKey);

                        // For Identity crypt filter return its instance.
                        if (cryptFilterNameValue == CryptFilterConstants.IdentityFilterValue)
                            return IdentityCryptFilter.Instance;

                        // For others try to load crypt filter form _loadedCryptFilters.
                        var cryptFilterName = Name.RemoveSlash(cryptFilterNameValue);
                        if (!string.IsNullOrEmpty(cryptFilterName))
                            return _loadedCryptFilters![cryptFilterName];
                    }

                }
                // Use IdentityCryptFilter (no encryption), if DecodeParms is not defined.
                else
                    return IdentityCryptFilter.Instance;

                throw TH.InvalidOperationException_CryptFilterDecodeParmsNotInitializedCorrectly();
            }

            // In general the identity crypt filter should be added to not encrypted dictionaries.
            // But some PDF tools don’t add it to the metadata dictionary if EncryptMetadata is set to false.
            // So if we didn’t find a crypt filter, we check if a metadata dictionary is not encrypted and
            // return the identity crypt filter in that case to avoid decrypting it.
            type = dictionary.Elements.GetName(PdfMetadata.Keys.Type);
            if (type == "/Metadata" && !GetEncryption().EncryptMetadata)
            {
                var possiblyReadableXml = dictionary.Stream?.ToString().TrimStart();
                if (possiblyReadableXml != null && possiblyReadableXml[0] == '<')
                    return IdentityCryptFilter.Instance;
            }

            if (PdfEmbeddedFileStream.IsEmbeddedFile(dictionary))
                return _defaultCryptFilterEmbeddedFileStreams;

            // Otherwise return the default crypt filter for streams.
            return _defaultCryptFilterStreams;
        }
        #endregion CryptFilters

        Dictionary<string, PdfCryptFilter>? _loadedCryptFilters;
        CryptFilterBase? _defaultCryptFilterStreams;
        CryptFilterBase? _defaultCryptFilterStrings;
        CryptFilterBase? _defaultCryptFilterEmbeddedFileStreams;

        /// <summary>
        /// Typical settings to initialize encryption with.
        /// With DefaultEncryption, the encryption can be set automized using PdfStandardSecurityHandler.SetPermission() with one single parameter.
        /// </summary>
        [Obsolete("Use PdfDefaultEncryption instead.")]
        public enum DefaultEncryption
        {
            /// <summary>
            /// Do not encrypt the PDF file.
            /// </summary>
            None = PdfDefaultEncryption.None,

            /// <summary>
            /// Use V4UsingAES, the most recent encryption method not requiring PDF 2.0.
            /// </summary>
            Default = PdfDefaultEncryption.Default,

            /// <summary>
            /// Encrypt with Version 1 (RC4 and a file encryption key length of 40 bits).
            /// </summary>
            V1 = PdfDefaultEncryption.V1,

            /// <summary>
            /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4) with a file encryption key length of 40 bits.
            /// </summary>
            V2With40Bits = PdfDefaultEncryption.V2With40Bits,

            /// <summary>
            /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4) with a file encryption key length of 128 bits.
            /// This was the default encryption in PDFsharp 1.5.
            /// </summary>
            V2With128Bits = PdfDefaultEncryption.V2With128Bits,

            /// <summary>
            /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using RC4.
            /// </summary>
            // ReSharper disable once InconsistentNaming
            V4UsingRC4 = PdfDefaultEncryption.V4UsingRC4,

            /// <summary>
            /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using AES (PDF 1.6).
            /// </summary>
            V4UsingAES = PdfDefaultEncryption.V4UsingAES,

            /// <summary>
            /// Encrypt with Version 5 (AES and a file encryption key length of 256 bits using a crypt filter, PDF 2.0).
            /// </summary>
            V5 = PdfDefaultEncryption.V5
        }

        static class CryptFilterConstants
        {
            public const string FilterValue = "/Crypt";

            public const string DecodeParmsTypeKey = "/Type";

            public const string DecodeParmsTypeValue = "/CryptFilterDecodeParms";

            public const string DecodeParmsNameKey = "/Name";

            public static readonly Func<PdfDictionary, bool> DecodeParmsPredicate = x => x.Elements.GetName(DecodeParmsTypeKey) == DecodeParmsTypeValue;

            public const string IdentityFilterValue = "/Identity";

            public const string StandardFilterName = "StdCF";
        }

        #region Keys
        /// <summary>
        /// Predefined keys of this dictionary.
        /// </summary>
        internal new sealed class Keys : PdfSecurityHandler.Keys
        {
            /// <summary>
            /// (Required) A number specifying which revision of the standard security handler
            /// shall be used to interpret this dictionary:
            /// 2 (Deprecated in PDF 2.0)
            ///     if the document is encrypted with a V value less than 2 and does not have any of
            ///     the access permissions set to 0 (by means of the P entry, below) that are designated
            ///     "Security handlers of revision 3 or greater".
            /// 3 (Deprecated in PDF 2.0)
            ///     if the document is encrypted with a V value of 2 or 3, or has any "Security handlers of revision 3 or
            ///     greater" access permissions set to 0.
            /// 4 (Deprecated in PDF 2.0)
            ///     if the document is encrypted with a V value of 4.
            /// 5 (PDF 2.0; deprecated in PDF 2.0)
            ///     Shall not be used. This value was used by a deprecated proprietary Adobe extension.
            /// 6 (PDF 2.0)
            ///     if the document is encrypted with a V value of 5.
            /// </summary>
            [KeyInfo(KeyType.Integer | KeyType.Required)]
            public const string R = "/R";

            /// <summary>
            /// (Required) A byte string,
            /// 32 bytes long if the value of R is 4 or less and 48 bytes long if the value of R is 6,
            /// based on both the owner and user passwords, that shall be
            /// used in computing the file encryption key and in determining whether a valid owner
            /// password was entered.
            /// </summary>
            [KeyInfo(KeyType.ByteString | KeyType.Required)]
            public const string O = "/O";

            /// <summary>
            /// (Required) A byte string,
            /// 32 bytes long if the value of R is 4 or less and 48 bytes long if the value of R is 6,
            /// based on the owner and user password, that shall be used in determining
            /// whether to prompt the user for a password and, if so, whether a valid user or owner
            /// password was entered.
            /// </summary>
            [KeyInfo(KeyType.ByteString | KeyType.Required)]
            public const string U = "/U";

            /// <summary>
            /// (Required if R is 6 (PDF 2.0))
            /// A 32-byte string, based on the owner and user password, that shall be used in computing the file encryption key. 
            /// </summary>
            [KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
            public const string OE = "/OE";

            /// <summary>
            /// (Required if R is 6 (PDF 2.0))
            /// A 32-byte string, based on the user password, that shall be used in computing the file encryption key.
            /// </summary>
            [KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
            public const string UE = "/UE";

            /// <summary>
            /// (Required) A set of flags specifying which operations shall be permitted when the document
            /// is opened with user access.
            /// </summary>
            [KeyInfo(KeyType.Integer | KeyType.Required)]
            public const string P = "/P";

            /// <summary>
            /// (Required if R is 6 (PDF 2.0))
            /// A 16-byte string, encrypted with the file encryption key, that contains an encrypted copy of the permissions flags.
            /// </summary>
            [KeyInfo("2.0", KeyType.ByteString | KeyType.Optional)]
            public const string Perms = "/Perms";

            /// <summary>
            /// (Optional; meaningful only when the value of V is 4 (PDF 1.5) or 5 (PDF 2.0)) Indicates whether
            /// the document-level metadata stream shall be encrypted.
            /// Default value: true.
            /// </summary>
            [KeyInfo(KeyType.Boolean | KeyType.Optional)]
            public const string EncryptMetadata = "/EncryptMetadata";

            /// <summary>
            /// Gets the KeysMeta for these keys.
            /// </summary>
            internal static DictionaryMeta Meta => _meta ??= CreateMeta(typeof(Keys));

            static DictionaryMeta? _meta;
        }

        /// <summary>
        /// Gets the KeysMeta of this dictionary type.
        /// </summary>
        internal override DictionaryMeta Meta => Keys.Meta;

        #endregion
    }
}
