// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf.Internal
{
    /// <summary>
    /// Represents a PDF object literally as a byte string.
    /// This class exists for debugging and testing purposes only,
    /// e.g. to create a non-existing reference for parser testing.
    /// Do not use this class to create valid PDF documents.
    /// </summary>
    public sealed class PdfDebugObject : PdfPrimitiveObject
    {
        /// <summary>
        /// Creates a new PdfRawItem from a byte string.
        /// </summary>
        public PdfDebugObject(PdfDocument doc, string literalContent)
            : base(doc, true)
        {
            LiteralContent = literalContent;
        }

        /// <summary>
        /// Gets or sets the byte string.
        /// </summary>
        public string LiteralContent { get; set; }

        internal override void WriteObject(PdfWriter writer)
        {
            writer.WriteBeginObject(this);
            writer.Write(new PdfLiteral(LiteralContent));
            writer.WriteEndObject();
        }

        /// <summary>
        /// Returns a string representation of the object.
        /// </summary>
        public override String ToString() => LiteralContent;
    }
}