// DELETE
//// PDFsharp - A .NET library for processing PDF
//// See the LICENSE file in the solution root for more information.

//using PdfSharp.Drawing;
//using PdfSharp.Fonts;
//using PdfSharp.Internal.OpenType;
//using System.Diagnostics;
//using System.Globalization;
//using System.Windows.Documents;

//namespace PdfSharp.Snippets.Font
//{
//    /// <summary>
//    /// empira internal font resolver for OpenType font registry.
//    /// </summary>
//    public class FontRegistryFontsFontResolver : IFontResolver2
//    {
//        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
//        {
            

//            //// Delegate everything else to PlatformFontResolver.
//            //return PlatformFontResolver.ResolveTypeface(familyName, isBold, isItalic);
//        }

//        public FontResolverInfo? ResolveTypeface(string familyName, XFontStyle fontStyle, XFontWeight fontWeight, XFontStretch fontStretch)
//        {
//            var family = OpenTypeFontFamily.GetFromName(familyName);
//            if (family == null)
//                return null;
//            var glyphTypeface = family.ResolveTypeface(fontStyle.ToOpenTypeStyle(), fontWeight, fontStretch);
//            if (glyphTypeface != null)
//            {
//                return new FontResolverInfo(glyphTypeface.Font.FontSource.Checksum.ToString(CultureInfo.InvariantCulture), false, false);
//            }
//            return null;
//            //var family = OpenTypeFontFamily.GetFromName(familyName);
//            //if (family == null)
//            //    return null;
//            //var glyphTypeface = family.ResolveTypeface(fontStyle.ToOpenTypeStyle(),  fontWeight,  fontStretch);
//            //if (glyphTypeface != null)
//            //{
//            //    return new FontResolverInfo(glyphTypeface.Font.FontSource.Checksum.ToString(CultureInfo.InvariantCulture), false, false);
//            //}
//            //return null;
//        }

//        ReadOnlyMemory<Byte> IFontResolver2.GetFont(string faceName)
//        {
//            if (OpenTypeFontSource.TryGetFontSource(faceName, out var fontSource))
//            {
//                return fontSource.Bytes;
//            }
//            Debug.Assert(false);
//            return null;
//        }
//    }
//}
