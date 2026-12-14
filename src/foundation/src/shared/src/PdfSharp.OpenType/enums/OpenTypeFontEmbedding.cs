// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Defines how a TrueType font is embedded in a PDF file.
    /// </summary>
    public enum OpenTypeFontEmbedding  // Keep in sync with PdfFontEmbedding.
    {
        /// <summary>
        /// OpenType font files with TrueType outline are embedded as a font subset.
        /// OpenType font files with PostScript outline are embedded as they are,
        /// because PDFsharp cannot compute subsets from this type of font files.
        /// </summary>
        TryComputeSubset = 0,

        /// <summary>
        /// The font file is completely embedded. No subset is computed.
        /// </summary>
        EmbedCompleteFontFile = 1,
    }
}
