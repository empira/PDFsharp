// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Drawing;
using PdfSharp.Internal.OpenType;

namespace PdfSharp.Fonts
{
    /// <summary>
    /// empira internal font resolver for OpenType font registry.
    /// </summary>
    class FontRegistryFontResolver : IFontResolver2
    {
        public FontResolverInfo? ResolveTypeface(string familyName, XFontStyle fontStyle, XFontWeight fontWeight, XFontStretch fontStretch)
        {
            var family = OpenTypeFontFamily.GetFromName(familyName);
            if (family == null)
                return null;
            var glyphTypeface = family.ResolveTypeface(fontStyle.ToOpenTypeStyle(), fontWeight.ToOpenTypeWeight(), fontStretch.ToOpenTypeStretch());
            if (glyphTypeface != null)
            {
                return new FontResolverInfo(glyphTypeface.Font.FontSource.Checksum.ToString(CultureInfo.InvariantCulture), false, false);
            }
            return null;
        }

        public ReadOnlyMemory<Byte> GetFont(string faceName)
        {
            if (OpenTypeFontSource.TryGetFontSource(faceName, out var fontSource))
            {
                return fontSource.Bytes;
            }
            Debug.Assert(false);
            return null;
        }
    }
}
