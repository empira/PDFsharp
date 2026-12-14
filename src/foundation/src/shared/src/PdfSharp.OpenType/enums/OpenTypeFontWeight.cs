// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// OpenTypeFontWeight structure describes the degree of blackness or thickness of strokes of characters in a font.
    /// </summary>
    public enum OpenTypeFontWeight
    {
        // Values must be in sync with WPF FontWeight and PSG FontWeight.

        /// <summary>
        /// A value that represents a "Thin" font weight.
        /// </summary>
        Thin = 100,

        /// <summary>
        /// A value that represents an "Ultra-light" font weight.
        /// </summary>
        UltraLight = 150,  // Not part of OpenType spec.

        /// <summary>
        /// A value that represents an "Extra-light" font weight.
        /// </summary>
        ExtraLight = 200,

        /// <summary>
        /// A value that represents a "Light" font weight.
        /// </summary>
        Light = 300,

        /// <summary>
        /// A value that represents a "Semi-light" font weight.
        /// </summary>
        SemiLight = 350,   // Not part of OpenType spec.

        /// <summary>
        /// A value that represents a "Normal" font weight.
        /// </summary>
        Normal = 400,

        /// <summary>
        /// A value that represents a "Medium" font weight.
        /// </summary>
        Medium = 500,

        /// <summary>
        /// A value that represents a "Semi-bold" font weight.
        /// </summary>
        SemiBold = 600,

        /// <summary>
        /// A value that represents a "Bold" font weight.
        /// </summary>
        Bold = 700,

        /// <summary>
        /// A value that represents an "Extra-bold" font weight.
        /// </summary>
        ExtraBold = 800,

        /// <summary>
        /// A value that represents a "Black" font weight.
        /// </summary>
        Black = 900,

        /// <summary>
        /// A value that represents an "Extra-black" font weight.
        /// </summary>
        ExtraBlack = 950,
    }
}
