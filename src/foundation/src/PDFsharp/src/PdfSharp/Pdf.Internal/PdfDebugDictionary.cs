// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Pdf.Actions;
using PdfSharp.Pdf.IO;
using System.Collections;
using System.Runtime.InteropServices;
using static PdfSharp.Pdf.IO.PdfWriter;

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Pdf.Internal
{
    /// <summary>
    /// Represents a PDF dictionary with an optional stream  literally as byte strings.
    /// This class exists for debugging and testing purposes only,
    /// Do not use this class to create valid PDF documents.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public sealed class PdfDebugDictionary : PdfDictionary
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDebugDictionary"/> class.
        /// </summary>
        public PdfDebugDictionary()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDebugDictionary"/> class.
        /// </summary>
        public PdfDebugDictionary(PdfDocument document)
            : base(document)
        { }

        /// <summary>
        /// Exists only because this type of constructor is required for als PDF dictionaries.
        /// The specified dictionary has no effect.
        /// </summary>
        internal PdfDebugDictionary(PdfDictionary _)
        { }
        
        /// <summary>
        /// Gets or sets the StreamLength of the stream.
        /// Value is not checked and can be different from the actual length of the stream.
        /// </summary>
        public int? StreamLength { get; set; }

        /// <summary>
        /// Gets or sets a byte string that defines literally the dictionary content part of this PDF dictionary.
        /// If this string is not defined, the regular elements are used.
        /// </summary>
        public string? LiteralDictionaryContent { get; set; }

        /// <summary>
        /// Gets or sets a byte string that defines literally the stream content part of this PDF dictionary.
        /// If this string is not defined, the regular stream content, if defined, is used.
        /// </summary>
        public string? LiteralStreamContent { get; set; }

        /// <summary>
        /// Gets or sets a byte string that defines literally what is used for 'endobj'.
        /// </summary>
        public string? LiteralEndObj { get; set; }

        /// <summary>
        /// Writes the content depending on the literal strings.
        /// </summary>
        internal override void WriteObject(PdfWriter writer)
        {
            if (IsIndirect)
                writer.WriteObjectAddress(this);

            // Add dummy entry for consistency check in regular WriteObject.
            writer.Stack.Add(new(this, 0));

            if (LiteralDictionaryContent != null)
            {
                writer.WriteRaw(LiteralDictionaryContent);
                if (LiteralDictionaryContent[^1] != Chars.LF)
                    writer.WriteRaw('\n');
            }
            else
            {
                if (StreamLength != null)
                    Elements[PdfStream.Keys.Length] = new PdfInteger(StreamLength.Value);

                PdfName[] keys = Elements.KeyNames;
                if (writer.IsVerboseLayout)
                {
                    var list = new List<PdfName>(keys);
                    list.Sort(Comparer);
                    list.CopyTo(keys, 0);
                }

                // Write begin dictionary.
                if (IsIndirect)
                {
                    writer.WriteRaw(writer.IsCompactLayout ? "<<" : "<<\n");
                }
                else
                {
                    if (writer.IsCompactLayout)
                        writer.WriteRaw("<<");
                    else
                    {
                        writer.NewLine();
                        writer.WriteSeparator(CharCat.Delimiter);
                        writer.WriteRaw("<<\n");
                    }
                }

                // Write dictionary content.
                foreach (var key in keys)
                    WriteDictionaryElement(writer, key);

                // Write end dictionary.
                if (IsIndirect)
                {
                    //if (writer.IsCompactLayout)
                    //{
                    if (Stream == null && LiteralStreamContent == null)
                        writer.WriteRaw(">>\n");
                    //}
                    //else
                    //{
                    //    if (Stream == null)
                    //        writer.WriteRaw(">>\n");
                    //}
                }
                else
                {
                    if (writer.IsCompactLayout)
                    {
                        writer.WriteSeparator(CharCat.NewLine);
                        writer.WriteRaw(">>");
                    }
                    else
                    {
                        writer.WriteSeparator(CharCat.NewLine);
                        writer.WriteRaw(writer.IsVerboseLayout ? ">>\n" : ">>");
                    }
                }
            }

            if (Stream != null && LiteralStreamContent == null)
            {
                // Case: Write regular stream content.

                //writer.WriteRaw(LiteralBeginStream ?? "streamxxx\n");
                WriteDictionaryStream(writer);
                //writer.WriteRaw(LiteralEndStream ?? "endstreamyyy\n");
            }
            else if (LiteralStreamContent != null)
            {
                // Case: Write literal stream content.

                writer.WriteRaw(LiteralStreamContent);
            }

            if (IsIndirect)
            {
                if (LiteralEndObj != null)
                {
                    writer.WriteRaw(LiteralEndObj);
                }
                else
                {

                    if (writer.IsCompactLayout)
                    {
                        writer.NewLine();
                        writer.WriteRaw("endobj\n");
                    }
                    else
                    {
                        writer.NewLine();
                        writer.WriteRaw("endobj\n");

                        if (writer.IsVerboseLayout)
                            writer.WriteRaw("%--------------------------------------------------------------------------------------------------\n");
                    }
                }
            }

            // Remove dummy entry.
            writer.Stack.RemoveAt(writer.Stack.Count - 1);

            // DELETE
            //            writer.WriteBeginObject(this);
            //
            //            if (Stream is not null && writer.EffectiveSecurityHandler != null)
            //            {
            //                // Encryption could change the size of the stream.
            //                // Encrypt the bytes before writing the dictionary to get and update the actual size.
            //                var bytes = (byte[])Stream.Value.Clone();
            //                writer.EffectiveSecurityHandler.EncryptStream(ref bytes, this);
            //                Stream.Value = bytes;
            //            }
            //            Elements[PdfStream.Keys.Length] = new PdfInteger(StreamLength);
            //            var keys = Elements.KeyNames;

            //#if DEBUG
            //            // Sort keys for debugging purposes. Comparing PDF files with for example programs like
            //            // Araxis Merge is easier with sorted keys.
            //            if (writer.Layout == PdfWriterLayout.Verbose)
            //            {
            //                var list = new List<PdfName>(keys);
            //                list.Sort(PdfName.Comparer);
            //                list.CopyTo(keys, 0);
            //            }
            //#endif

            //            foreach (var key in keys)
            //                WriteDictionaryElement(writer, key);
            //            if (Stream != null)
            //                WriteDictionaryStream(writer);
            //writer.WriteEndObject();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        //string DebuggerDisplay => Invariant($"PdfDebugDictionary({ObjectID.DebuggerDisplay},[{Elements.Count}])={_elements?.DebuggerDisplay}");
        string DebuggerDisplay => "TODO";
    }
}

namespace PdfSharp.Pdf.Internal
{
    // TODO implementation

    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public sealed class PdfDebugArray : PdfArray
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDebugArray"/> class.
        /// </summary>
        public PdfDebugArray(string literalContent = "[]")
        {
            LiteralContent = literalContent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfDebugArray"/> class.
        /// </summary>
        public PdfDebugArray(PdfDocument document, string literalContent = "[]")
            : base(document)
        {
            LiteralContent = literalContent;
        }

        /// <summary>
        /// Gets or sets a byte string that defines literally the content of this PDF array.
        /// </summary>
        public string LiteralContent { get; set; }

        internal override void WriteObject(PdfWriter writer)
        {
            if (IsIndirect)
                writer.WriteObjectAddress(this);

            writer.WriteRaw(LiteralContent);
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        //string DebuggerDisplay => Invariant($"PdfDebugDictionary({ObjectID.DebuggerDisplay},[{Elements.Count}])={_elements?.DebuggerDisplay}");
        string DebuggerDisplay => LiteralContent;
    }
}
