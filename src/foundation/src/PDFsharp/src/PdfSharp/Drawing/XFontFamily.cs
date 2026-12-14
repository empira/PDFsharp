// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#define NEW_CALCULATION  // TODO HACK DELETE REVIEW

using PdfSharp.Fonts;
using PdfSharp.Internal;
using PdfSharp.Internal.OpenType;
#if GDI
using GdiFont = System.Drawing.Font;
using GdiFontFamily = System.Drawing.FontFamily;
using GdiFontStyle = System.Drawing.FontStyle;
#endif
#if WPF
using PdfSharp.Fonts.Internal;
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfFontStyle = System.Windows.FontStyle;
#endif

namespace PdfSharp.Drawing
{
    /// <summary>
    /// Defines a group of typefaces having a similar basic design and certain variations in styles.
    /// </summary>
    public sealed class XFontFamily
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XFontFamily"/> class.
        /// </summary>
        /// <param name="familyName">The family name of a font.</param>
        public XFontFamily(string familyName)
        {
            _familyInternal = FontFamilyInternal.GetOrCreateFromName(familyName, true);
        }

        internal XFontFamily(OpenTypeFontFamily otFontFamily)
        {
            _familyInternal = FontFamilyInternal.GetOrCreateFromOTFontFamily(otFontFamily);
        }

        internal XFontFamily(string familyName, bool createPlatformObjects)
        {
            _familyInternal = FontFamilyInternal.GetOrCreateFromName(familyName, createPlatformObjects);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFontFamily"/> class from FontFamilyInternal.
        /// </summary>
        XFontFamily(FontFamilyInternal fontFamilyInternal)
        {
            _familyInternal = fontFamilyInternal;
        }

        /// <summary>
        /// An XGlyphTypeface for a font source that comes from a custom font resolver
        /// creates a solitary font family exclusively for it.
        /// </summary>
        internal static XFontFamily GetOrCreateFontFamily(string name)
        {
            // Custom font resolver face names must not clash with platform family names.
            var fontFamilyCache = PsGlobals.Global.Fonts.PSFontFamilyCache;
            var fontFamilyInternal = fontFamilyCache.GetFamilyByName(name);
            if (fontFamilyInternal == null)
            {
                fontFamilyInternal = FontFamilyInternal.GetOrCreateFromName(name, false);
                fontFamilyInternal = fontFamilyCache.CacheOrGetFontFamily(fontFamilyInternal);
            }

            // Create font family and save it in cache. Do not try to create platform objects.
            return new(fontFamilyInternal);
        }

#if GDI
        internal static XFontFamily GetOrCreateFromGdi(GdiFont font)
        {
            var fontFamilyInternal = FontFamilyInternal.GetOrCreateFromGdi(font.FontFamily);
            return new XFontFamily(fontFamilyInternal);
        }
#endif
#if WPF
        internal static XFontFamily GetOrCreateFromWpf(WpfFontFamily wpfFontFamily)
        {
            FontFamilyInternal fontFamilyInternal = FontFamilyInternal.GetOrCreateFromWpf(wpfFontFamily);
            return new(fontFamilyInternal);
        }
#endif

        /// <summary>
        /// Gets the name of the font family.
        /// </summary>
        public string Name => _familyInternal.Name;

        /// <summary>
        /// Returns the cell ascent, in design units, of the XFontFamily object of the specified style.
        /// </summary>
        public int GetCellAscent(XFontStyleEx style)
        {
#if DEBUG
            CheckFontMetrics(style);
#endif
            var otGlyphTypeface = GetGlyphTypeface(style);
            if (otGlyphTypeface == null)
            {
                //HACK
                Debug.Assert(false,"Should not come here anymore.");
                return _familyInternal.OTFontFamily.ReferenceGlyphTypeface.FontDescriptor.Ascender;
            }
            return otGlyphTypeface.Font.FontDescriptor.Ascender;
        }

        /// <summary>
        /// Returns the cell descent, in design units, of the XFontFamily object of the specified style.
        /// </summary>
        public int GetCellDescent(XFontStyleEx style)
        {
#if DEBUG
            CheckFontMetrics(style);
#endif
            var otGlyphTypeface = GetGlyphTypeface(style);
            if (otGlyphTypeface == null)
            {
                //HACK
                Debug.Assert(false, "Should not come here anymore.");
                return _familyInternal.OTFontFamily.ReferenceGlyphTypeface.FontDescriptor.Descender;
            }
            return otGlyphTypeface.Font.FontDescriptor.Descender;
        }

        /// <summary>
        /// Gets the height, in font design units, of the em square for the specified style.
        /// </summary>
        public int GetEmHeight(XFontStyleEx style)
        {
#if DEBUG
            var cacheDump = FontFactory.GetFontCachesState();
            CheckFontMetrics(style);
#endif
            //var otFont = GetFontFace(style);
            var otGlyphTypeface = GetGlyphTypeface(style);
            if (otGlyphTypeface == null)
            {
                //HACK
                Debug.Assert(false, "Should not come here anymore.");
                return _familyInternal.OTFontFamily.ReferenceGlyphTypeface.FontDescriptor.UnitsPerEm;
            }
            return otGlyphTypeface.Font.FontDescriptor.UnitsPerEm;
        }

        /// <summary>
        /// Returns the line spacing, in design units, of the FontFamily object of the specified style.
        /// The line spacing is the vertical distance between the baselines of two consecutive lines of text.
        /// </summary>
        public int GetLineSpacing(XFontStyleEx style)
        {
#if DEBUG
            CheckFontMetrics(style);
#endif
            //var otFont = GetFontFace(style);
            var otGlyphTypeface = GetGlyphTypeface(style);
            if (otGlyphTypeface == null)
            {
                //HACK
                return _familyInternal.OTFontFamily.ReferenceGlyphTypeface.FontDescriptor.LineSpacing;
            }
            return otGlyphTypeface.Font.FontDescriptor.LineSpacing;
        }

#if DEBUG
        // REVIEW
        void CheckFontMetrics(XFontStyleEx style)
        {
            // Some font metrics must be equal of all fonts within a family.
            var otGlyphTypeface1 = GetGlyphTypeface(style);
            Debug.Assert(otGlyphTypeface1 != null, "Should not happen.");
            var otGlyphTypeface2 = _familyInternal.OTFontFamily.ReferenceGlyphTypeface;
            Debug.Assert(otGlyphTypeface2 != null, "Should not happen.");
            if (ReferenceEquals(otGlyphTypeface1, otGlyphTypeface2))
                return;
            var fd1 = otGlyphTypeface1.Font.FontDescriptor;
            var fd2 = otGlyphTypeface2.FontDescriptor;
            if (ReferenceEquals(fd1, fd2))
                return;
            Debug.Assert(fd1.Ascender == fd2.Ascender);
            Debug.Assert(fd1.Descender == fd2.Descender);
            Debug.Assert(fd1.LineSpacing == fd2.LineSpacing);
            Debug.Assert(fd1.Leading == fd2.Leading);
            Debug.Assert(fd1.UnitsPerEm == fd2.UnitsPerEm);
        }
#endif
        //public string GetName(int language);

        /// <summary>
        /// Indicates whether the specified FontStyle enumeration is available.
        /// </summary>
        public bool IsStyleAvailable(XFontStyleEx style)
        {
            // Clear underline and strikeout.
            XFontStyleEx xStyle = style & XFontStyleEx.BoldItalic;
//#if CORE
//            var otGlyphTypeface = GetGlyphTypeface(style);
//            return otGlyphTypeface != null;
//#endif
#if GDI
            if (GdiFamily != null!)
                return GdiFamily.IsStyleAvailable((GdiFontStyle)xStyle);
#endif
#if WPF
            if (WpfFamily != null!)
                return FontHelper.IsStyleAvailable(this, xStyle);
#endif
            // Always last try because font may be realized as a result of a font resolver.
            var otGlyphTypeface = GetGlyphTypeface(style);
            return otGlyphTypeface != null;
        }

        /// <summary>
        /// Returns an array that contains all the FontFamily objects associated with the current graphics context.
        /// </summary>
        [Obsolete("Use platform API directly.")]
        public static XFontFamily[] Families => throw new InvalidOperationException("Obsolete and not implemented anymore.");

        /// <summary>
        /// Returns an array that contains all the FontFamily objects available for the specified 
        /// graphics context.
        /// </summary>
        [Obsolete("Use platform API directly.")]
        public static XFontFamily[] GetFamilies(XGraphics graphics)
        {
            throw new InvalidOperationException("Obsolete and not implemented anymore.");
        }

#if GDI
        /// <summary>
        /// Gets the underlying GDI+ font family object.
        /// Is null if the font was created by a font resolver.
        /// </summary>
        internal GdiFontFamily? GdiFamily => _familyInternal.GdiFamily;
#endif
#if WPF
        /// <summary>
        /// Gets the underlying WPF font family object.
        /// Is null if the font was created by a font resolver.
        /// </summary>
        internal WpfFontFamily WpfFamily => _familyInternal.WpfFamily;
#endif

        /// <summary>
        /// Gets the glyph typeface with the style Regular, Bold, Italic, or BoldItalic.
        /// Returns null if no such glyph typeface exists.
        /// </summary>
        OpenTypeGlyphTypeface? GetGlyphTypeface(XFontStyleEx style)
        {
            var key = OtKeyHelper.ComputeTypefaceStyleKey(
                (style & XFontStyleEx.Italic) != 0 ? OpenTypeFontStyle.Italic : OpenTypeFontStyle.Normal,
                (style & XFontStyleEx.Bold) != 0 ? OpenTypeFontWeight.Bold : OpenTypeFontWeight.Normal,
                OpenTypeFontStretch.Normal);

            var success = _familyInternal.OTFontFamily.TryGetGlyphTypeface(key, out var glyphTypeface);
            return glyphTypeface;
        }

        /// <summary>
        /// The implementation singleton of font family;
        /// </summary>
        readonly FontFamilyInternal _familyInternal;
    }
}
