// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// OpenTypeFontStyle structure describes the style of a font.
    /// </summary>
    public enum OpenTypeFontStyle
    {
        // Values must be in sync with WPF FontStyle and PSG FontStyle.

        /// <summary>
        /// Represents a normal font style.
        /// </summary>
        Normal = 0,

        /// <summary>
        /// Represents an oblique font style.
        /// </summary>
        Oblique = 1,

        /// <summary>
        /// Represents an italic font style.
        /// </summary>
        Italic = 2
    }
}
