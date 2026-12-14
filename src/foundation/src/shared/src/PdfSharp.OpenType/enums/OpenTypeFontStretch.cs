// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// OpenTypeFontStretch structure describes relative change from the normal aspect ratio
    /// as specified by a font designer for the glyphs in a font.
    /// </summary>
    public enum OpenTypeFontStretch
    {
        // Values must be in sync with WPF FontStretch and PSG FontStretch.

        /// <summary>
        /// Predefined Open Type font stretch : Ultra-condensed.
        /// </summary>
        UltraCondensed = 1,

        /// <summary>
        /// Predefined Open Type font stretch : Extra-condensed.
        /// </summary>
        ExtraCondensed = 2,

        /// <summary>
        /// Predefined Open Type font stretch : Condensed.
        /// </summary>
        Condensed = 3,

        /// <summary>
        /// Predefined Open Type font stretch : Semi-condensed.
        /// </summary>
        SemiCondensed = 4,

        /// <summary>
        /// Predefined Open Type font stretch : Normal.
        /// </summary>
        Normal = 5,

        /// <summary>
        /// Predefined Open Type font stretch : Semi-expanded.
        /// </summary>
        SemiExpanded = 6,

        /// <summary>
        /// Predefined Open Type font stretch : Expanded.
        /// </summary>
        Expanded = 7,

        /// <summary>
        /// Predefined Open Type font stretch : Extra-expanded.
        /// </summary>
        ExtraExpanded = 8,

        /// <summary>
        /// Predefined Open Type font stretch : Ultra-expanded.
        /// </summary>
        UltraExpanded = 9
    }
}
