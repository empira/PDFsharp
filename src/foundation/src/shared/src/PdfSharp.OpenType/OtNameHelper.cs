// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Internal static helper functions.
    /// </summary>
    public static class OtNameHelper
    {
        /// <summary>
        /// Computes the face name (subfamily name) from the specified font styles.
        /// </summary>
        public static string ComputeFaceName(OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch)
        {
            if (fontStyle == OpenTypeFontStyle.Normal &&
                fontWeight == OpenTypeFontWeight.Normal &&
                fontStretch == OpenTypeFontStretch.Normal)
                return "Regular";

            var sb = new StringBuilder();
            string weight = fontWeight switch
            {
                OpenTypeFontWeight.Thin => "Thin",
                OpenTypeFontWeight.UltraLight => "Ultra Light",
                OpenTypeFontWeight.ExtraLight => "Extra Light",
                OpenTypeFontWeight.Light => "Light",
                OpenTypeFontWeight.SemiLight => "Semi Light",
                OpenTypeFontWeight.Normal => "",
                OpenTypeFontWeight.Medium => "Medium",
                OpenTypeFontWeight.SemiBold => "Semi Bold",
                OpenTypeFontWeight.Bold => "Bold",
                OpenTypeFontWeight.ExtraBold => "Extra Bold",
                OpenTypeFontWeight.Black => "Black",
                OpenTypeFontWeight.ExtraBlack => "Extra Black",
                _ => ""
            };
            sb.Append(weight);
            bool appendBlank = weight.Length > 0;

            string style = fontStyle switch
            {
                OpenTypeFontStyle.Normal => "",
                OpenTypeFontStyle.Oblique => "Oblique",
                OpenTypeFontStyle.Italic => "Italic",
                _ => ""
            };
            if (style.Length > 0)
            {
                if (appendBlank)
                    sb.Append(' ');
                sb.Append(style);
                appendBlank = true;
            }

            string stretch = fontStretch switch
            {
                OpenTypeFontStretch.UltraCondensed => "Ultra Condensed",
                OpenTypeFontStretch.ExtraCondensed => "Extra Condensed",
                OpenTypeFontStretch.Condensed => "Condensed",
                OpenTypeFontStretch.SemiCondensed => "Semi Condensed",
                OpenTypeFontStretch.Normal => "",
                OpenTypeFontStretch.SemiExpanded => "Semi Expanded",
                OpenTypeFontStretch.Expanded => "Expanded",
                OpenTypeFontStretch.ExtraExpanded => "Extra Expanded",
                OpenTypeFontStretch.UltraExpanded => "Ultra Expanded",
                _ => ""
            };
            if (stretch.Length > 0)
            {
                if (appendBlank)
                    sb.Append(' ');
                sb.Append(stretch);
            }

            return sb.ToString();
        }
    }
}
