// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Internal;
using PdfSharp.Internal.OpenType;

#if GDI
using PdfSharp.Internal.Threading;
using GdiFontFamily = System.Drawing.FontFamily;
#endif
#if WPF
using PdfSharp.Internal.Threading;
using PdfSharp.Fonts.Internal;
using WpfFontFamily = System.Windows.Media.FontFamily;
#endif

// ReSharper disable ConvertToAutoProperty
// ReSharper disable ConvertPropertyToExpressionBody

namespace PdfSharp.Fonts
{
    /// <summary>
    /// Internal implementation class of XFontFamily.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    sealed class FontFamilyInternal
    {
        FontFamilyInternal(string familyName, bool createPlatformObjects)
        {
            OTFontFamily = OpenTypeFontFamily.GetOrCreateFontFamily(familyName);
            _sourceName = OTFontFamily.FamilyName;
#if GDI
            if (createPlatformObjects)
            {
                try
                {
                    _gdiFontFamily = new GdiFontFamily(familyName);
                    _sourceName = _gdiFontFamily.Name;
                }
                catch
                {
                    // Do nothing.
                }
            }
#endif
#if WPF
            if (createPlatformObjects)
            {
                try
                {
                    _wpfFontFamily = new WpfFontFamily(familyName);
                    _sourceName = _wpfFontFamily.FamilyNames[FontHelper.XmlLanguageEnUs];
                }
                catch
                {
                    // Do nothing.
                }
            }
#endif
        }

        FontFamilyInternal(OpenTypeFontFamily otFontFamily)
        {
            _sourceName = otFontFamily.FamilyName;
            OTFontFamily = otFontFamily;
        }

#if GDI
        FontFamilyInternal(GdiFontFamily gdiFontFamily)
        {
            _sourceName = gdiFontFamily.Name;
            _gdiFontFamily = gdiFontFamily;
            OTFontFamily = OpenTypeFontFamily.GetOrCreateFontFamily(gdiFontFamily.Name);
        }
#endif
#if WPF
        FontFamilyInternal(WpfFontFamily wpfFontFamily)
        {
            _sourceName = wpfFontFamily.Source;
            var name = wpfFontFamily.FamilyNames[FontHelper.XmlLanguageEnUs];
            _wpfFontFamily = wpfFontFamily;
            OTFontFamily = OpenTypeFontFamily.GetOrCreateFontFamily(name);
        }
#endif

        internal static FontFamilyInternal GetOrCreateFromName(string familyName, bool createPlatformObject)
        {
            var fontFamilyCache = PsGlobals.Global.Fonts.PSFontFamilyCache;
            var family = fontFamilyCache.GetFamilyByName(familyName);
            if (family != null)
                return family;

            family = new(familyName, createPlatformObject);
            family = fontFamilyCache.CacheOrGetFontFamily(family);
            return family;
        }

        internal static FontFamilyInternal GetOrCreateFromOTFontFamily(OpenTypeFontFamily otFontFamily)
        {
            var fontFamilyCache = PsGlobals.Global.Fonts.PSFontFamilyCache;
            var family = fontFamilyCache.GetFamilyByName(otFontFamily.FamilyName);
            if (family != null)
                return family;

            family = new(otFontFamily);
            family = fontFamilyCache.CacheOrGetFontFamily(family);
            return family;
        }

#if GDI
        internal static FontFamilyInternal GetOrCreateFromGdi(GdiFontFamily gdiFontFamily)
        {
            try
            {
                Locks.EnterFontManagement();
                FontFamilyInternal fontFamily = new FontFamilyInternal(gdiFontFamily);
                var fontFamilyCache = PsGlobals.Global.Fonts.PSFontFamilyCache;
                fontFamily = fontFamilyCache.CacheOrGetFontFamily(fontFamily);
                return fontFamily;
            }
            finally { Locks.ExitFontManagement(); }
        }
#endif

#if WPF
        internal static FontFamilyInternal GetOrCreateFromWpf(WpfFontFamily wpfFontFamily)
        {
            FontFamilyInternal fontFamily = new FontFamilyInternal(wpfFontFamily);
            var fontFamilyCache = PsGlobals.Global.Fonts.PSFontFamilyCache;
            fontFamily = fontFamilyCache.CacheOrGetFontFamily(fontFamily);
            return fontFamily;
        }
#endif
        ///// <summary>
        ///// Gets the family name this family was originally created with.
        ///// </summary>
        //public string SourceName => _sourceName;
        readonly string _sourceName;

        /// <summary>
        /// Gets the name that uniquely identifies this font family.
        /// </summary>
        public string Name => OTFontFamily.FamilyName;

        /// <summary>
        /// Gets the OpenTypeFontFamily.
        /// </summary>
        public OpenTypeFontFamily OTFontFamily { get; }

#if GDI
        /// <summary>
        /// Gets the underlying GDI+ font family object.
        /// Is null if the font was created by a font resolver.
        /// </summary>
        public GdiFontFamily? GdiFamily => _gdiFontFamily;

        readonly GdiFontFamily? _gdiFontFamily;
#endif

#if WPF
        /// <summary>
        /// Gets the underlying WPF font family object.
        /// Is null if the font was created by a font resolver.
        /// </summary>
        public WpfFontFamily WpfFamily => _wpfFontFamily;

        readonly WpfFontFamily _wpfFontFamily = null!;
#endif

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        internal string DebuggerDisplay
            => $"FontFamilyInternal: '{Name}', {OTFontFamily.GetGlyphTypefaces().Count} typefaces";
    }
}
