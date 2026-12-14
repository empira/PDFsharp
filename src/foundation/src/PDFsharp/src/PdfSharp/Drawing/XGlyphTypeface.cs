// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Logging;
using PdfSharp.Internal;
using PdfSharp.Internal.OpenType;
using PdfSharp.Internal.Threading;
using PdfSharp.Fonts.Internal;
using PdfSharp.Fonts;
#if GDI
using GdiFont = System.Drawing.Font;
using GdiFontStyle = System.Drawing.FontStyle;
#endif
#if WPF
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfTypeface = System.Windows.Media.Typeface;
using WpfGlyphTypeface = System.Windows.Media.GlyphTypeface;
using WpfFontStyles = System.Windows.FontStyles;
using WpfStyleSimulations = System.Windows.Media.StyleSimulations;
#endif

namespace PdfSharp.Drawing
{
    /// <summary>
    /// Specifies a physical font face that corresponds to a font file on the disk or in memory.
    /// You cannot create an instance directly. It is internally created by PDFsharp when you create
    /// an XFont instance.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
public sealed class XGlyphTypeface
{
    // TODO review
    // Since PDFsharp 7 it based directly on OpenTypeGlyphTypeface.
    // An XGlyphTypeface is uniquely identified by it selection key.
    // It combines the family name, font style, font weight, font stretch, style simulations.
    // E.g. "Arial|0|400|5/I-". The face name is not part of the key anymore.
    // Only the first instance with a particular selection key is cached.

    /// <summary>
    /// Initializes a new instance of the <see cref="XGlyphTypeface"/> class.
    /// Used from PdfSharp.Graphics.Pdf.
    /// </summary>
    XGlyphTypeface(OpenTypeGlyphTypeface otGlyphTypeface)
    {
        // otGlyphTypeface.FontFamily is created on demand if the underlying gtf is not cached.
        FontFamily = new XFontFamily(otGlyphTypeface.FontFamily);
        FontSource = XFontSource.GetOrCreateFrom(otGlyphTypeface.Font.FontSource);

        OtGlyphTypeface = otGlyphTypeface;
        //StyleSimulations = (otGlyphTypeface.IsBoldSimulated ? XStyleSimulations.BoldSimulation : XStyleSimulations.None) |
        //                   (otGlyphTypeface.IsItalicSimulated ? XStyleSimulations.ItalicSimulation : XStyleSimulations.None);
        Initialize();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="XGlyphTypeface"/> class by a font source.
    /// </summary>
    internal XGlyphTypeface(XFontSource xFontSource, int faceIndex = 1)
    {
        Debug.Assert(faceIndex == 1, "TTCF nyi");
        FontSource = xFontSource;
        var otf = xFontSource.OTFont;
        string familyName = otf.name.FamilyName;
        var otfam = OpenTypeFontFamily.GetOrCreateFontFamily(familyName);
        FontFamily = new XFontFamily(otfam);
        OtGlyphTypeface = new(otf, OpenTypeStyleSimulations.None, null);
        Initialize();
    }

#if CORE
#if true_ // DELETE
        XGlyphTypeface(string xgtKey, XFontFamily xFontFamily, XFontSource xFontSource, XStyleSimulations xStyleSimulations, int _)
        {
            FontFamily = xFontFamily;
            FontSource = xFontSource;

            Debug.Assert(xFontSource.OTFont != null);

            Debug.Assert(false, "eliminate this constructor.");

            OtGlyphTypeface = new(xFontSource.OTFont, (OpenTypeStyleSimulations)xStyleSimulations);
            //(xStyleSimulations & XStyleSimulations.BoldSimulation) != 0,
            //(xStyleSimulations & XStyleSimulations.ItalicSimulation) != 0);
            //Lu/cida Console fails her.
            //Debug.Assert(key == OTGlyphTypeface.Key);

            //StyleSimulations = xStyleSimulations;
            Initialize();
        }
#endif
        XGlyphTypeface(string xgtKey, XFontFamily xFontFamily,
            XFontStyle xFontStyle, XFontWeight xFontWeight, XFontStretch xFontStretch,
            XFontSource xFontSource, XStyleSimulations xStyleSimulations)
        {
            FontFamily = xFontFamily;
            FontSource = xFontSource;

            Debug.Assert(xFontSource.OTFont != null);

            // If the requested family name is identical to the underlying OpenType family name,
            // we already have the canonical OpenType glyph typeface created. Otherwise, we create
            // a new OpenType glyph typeface with the requested family name that based on the same
            // underlying OpenType font.

            //static OpenTypeGlyphTypeface GetOrCreate(string familyName,
            //    OpenTypeFontStyle style, OpenTypeFontWeight weight, OpenTypeFontStretch stretch,
            //    OpenTypeFontSource otFontSource, bool isBoldSimulated, bool isObliqueSimulated)

            OtGlyphTypeface = OpenTypeGlyphTypeface.GetOrCreate(xFontFamily.Name,
                xFontStyle.ToOpenTypeStyle(),
                xFontWeight.ToOpenTypeWeight(),
                xFontStretch.ToOpenTypeStretch(),
                xFontSource.OTFontSource,
                (OpenTypeStyleSimulations)xStyleSimulations);
            OtGlyphTypeface.AddToCaches();

            FontName = DisplayName = OtFont.name.FullFontName;
            if (String.IsNullOrEmpty(DisplayName))
            {
                FontName = DisplayName = FamilyName;
                if (!String.IsNullOrEmpty(FaceName))
                    DisplayName += " (" + FaceName + ")";
            }
        }
#endif

#if GDI
        XGlyphTypeface(string key, XFontFamily fontFamily,
            XFontStyle xFontStyle, XFontWeight xFontWeight, XFontStretch xFontStretch,
            XFontSource fontSource, XStyleSimulations styleSimulations, GdiFont? gdiFont)
        {
            FontFamily = fontFamily;
            FontSource = fontSource;
            //OtGlyphTypeface = OpenTypeGlyphTypeface.GetOrCreate(fontSource.OTFontSource, (OpenTypeStyleSimulations)styleSimulations);
            OtGlyphTypeface = OpenTypeGlyphTypeface.GetOrCreate(fontFamily.Name,
                xFontStyle.ToOpenTypeStyle(),
                xFontWeight.ToOpenTypeWeight(),
                xFontStretch.ToOpenTypeStretch(),
                fontSource.OTFontSource,
                (OpenTypeStyleSimulations)styleSimulations);
            OtGlyphTypeface.AddToCaches();
            GdiFont = gdiFont;
            Initialize();
        }
#endif

#if WPF
    XGlyphTypeface(string key, XFontFamily fontFamily,
        XFontStyle xFontStyle, XFontWeight xFontWeight, XFontStretch xFontStretch,
        XFontSource fontSource, XStyleSimulations styleSimulations, WpfTypeface? wpfTypeface, WpfGlyphTypeface? wpfGlyphTypeface)
    {
        FontFamily = fontFamily;
        FontSource = fontSource;
        //StyleSimulations = styleSimulations;
        //OtGlyphTypeface = OpenTypeGlyphTypeface.GetOrCreate(fontSource.OTFontSource, (OpenTypeStyleSimulations)styleSimulations);
        OtGlyphTypeface = OpenTypeGlyphTypeface.GetOrCreate(fontFamily.Name,
            xFontStyle.ToOpenTypeStyle(),
            xFontWeight.ToOpenTypeWeight(),
            xFontStretch.ToOpenTypeStretch(),
            fontSource.OTFontSource,
            (OpenTypeStyleSimulations)styleSimulations);
        OtGlyphTypeface.AddToCaches();
        //Debug.Assert(key == OtGlyphTypeface.GTfKey);
        WpfTypeface = wpfTypeface;
        WpfGlyphTypeface = wpfGlyphTypeface;
        Initialize();
    }
#endif
        /// <summary>
        /// Creates an XGlyphTypeface from a font source.
        /// </summary>
        public static XGlyphTypeface CreateFrom(XFontSource fontSource, int faceIndex = 1)
    {
        Debug.Assert(false, "TODO");
        var gTf = new XGlyphTypeface(fontSource, faceIndex);
        return gTf;
    }

    /// <summary>
    /// Gets or creates an XGlyphTypeface.
    /// </summary>
    /// <exception cref="InvalidOperationException">No appropriate font found for family name '{familyName}'.</exception>
    internal static XGlyphTypeface GetOrCreateFrom(string familyName, FontResolvingOptions fontResolvingOptions)
    {
        // Check cache for requested type face.
        string gTfKey = ComputeGlyphTypefaceKey(familyName, fontResolvingOptions);
        XGlyphTypeface? glyphTypeface;
        try
        {
            // Lock around TryGetGlyphTypeface and AddGlyphTypeface.
            Locks.EnterFontManagement();

            // Step 1: Already resolved before?

            var glyphTypefaceCache = PsGlobals.Global.Fonts.PSGlyphTypefaceCache;
            if (glyphTypefaceCache.TryGetGlyphTypeface(gTfKey, out glyphTypeface))
            {
                // Just return existing glyph typeface.
                return glyphTypeface;
            }

            // Step 2a: Try to resolve using custom or platform font resolver.

            // Resolve typeface by FontFactory. If no success, try fallback font resolver.
            FontResolverInfo? fontResolverInfo = null;
            try  // Custom font resolvers may throw an exception.
            {
                // Try custom font resolver without fallback.
                fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, gTfKey, false);
            }
            catch (Exception ex)
            {
                LogErrorBecauseFontResolverThrowsException(familyName, ex);
            }

            if (fontResolverInfo == null)
            {
                // Step 2b: Try to resolve using fallback resolver.

                try  // Custom fallback font resolvers may throw an exception.
                {
                    // Try fallback font resolver.
                    fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, gTfKey, true);
                }
                catch (Exception ex)
                {
                    LogErrorBecauseFontResolverThrowsException(familyName, ex);
                }
                //}

                if (fontResolverInfo == null)
                {
                    // No fallback - just stop.
#if CORE
                        if (GlobalFontSettings.FontResolver is null)
                        {
                            throw new InvalidOperationException(
                                $"No appropriate font found for family name '{familyName}'. " +
                                       "Implement IFontResolver and assign to 'GlobalFontSettings.FontResolver' to use fonts. " +
                                       $"See {UrlLiterals.LinkToFontResolving}");
                        }
#endif
#if DEBUG
                    var dump = FontFactory.GetFontCachesState();
#endif
                    throw new InvalidOperationException($"No appropriate font found for family name '{familyName}'.");
                }
            }

            static void LogErrorBecauseFontResolverThrowsException(string name, Exception ex)
                => PdfSharpLogHost.Logger.LogError("A font resolver cannot resolve font family '{familyName}' and throws an exception, " +
                                                   "but it must return null if the font cannot be resolved. Exception text: " + ex.Message, name);
#if GDI
                // Declare variable at outer scope.
                GdiFont? gdiFont = null;
#endif
#if WPF
            // ReSharper disable once TooWideLocalVariableScope
            // ReSharper disable once RedundantAssignment
            // Declare variable at outer scope.
            WpfFontFamily? wpfFontFamily = null;
            WpfTypeface? wpfTypeface = null;
            WpfGlyphTypeface? wpfGlyphTypeface = null;
#endif
            // Now the font resolving process is successfully completed.
            // XFontSource and OpenTypeFontSource are loaded.
            // OpenTypeFontSource has created the canonical OpenTypeFont and its OpenTypeFontDescriptor.
#if DEBUG
            // Let’s have a look...
            var cacheDump = FontFactory.GetFontCachesState();
#endif
            // Step 3: Get or create XFontFamily

            // Now create the font family at the first.
            XFontFamily? fontFamily;
            if (fontResolverInfo is PlatformFontResolverInfo platformFontResolverInfo)
            {
                // Case: fontResolverInfo was created by platform font resolver
                // and contains platform specific objects that are reused.
#if CORE
                    // Get or create font family for custom font resolver retrieved font source.
                    fontFamily = XFontFamily.GetOrCreateFontFamily(familyName);
#endif
#if GDI
                    // Reuse GDI+ font from platform font resolver.
                    gdiFont = platformFontResolverInfo.GdiFont;
                    fontFamily = XFontFamily.GetOrCreateFromGdi(gdiFont);
#endif
#if WPF
                // Reuse WPF font family created from platform font resolver.
                wpfFontFamily = platformFontResolverInfo.WpfFontFamily;
                wpfTypeface = platformFontResolverInfo.WpfTypeface;
                wpfGlyphTypeface = platformFontResolverInfo.WpfGlyphTypeface;
                fontFamily = XFontFamily.GetOrCreateFromWpf(wpfFontFamily);
#endif
            }
            else
            {
                // Case: fontResolverInfo was created by a custom font resolver.

                // Get or create font family for custom font resolver retrieved font source.
                fontFamily = XFontFamily.GetOrCreateFontFamily(familyName);
            }

            // We have a valid font resolver info. That means we also have an XFontSource object loaded in the cache.
            // It is cached under the font resolver info face name.

            var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;

            // The font resolver face name maps directly to the font source,
            // regardless of the typeface name that was originally resolved and
            // the underlying real OpenType name.
            //var fontSource = fontSourceCache.GetFontSourceByKey(fontResolverInfo.FaceName);
            if (!fontSourceCache.TryGetFontSource(fontResolverInfo.FaceName, out var fontSource))
            {
                Debug.Assert(false, $"An XFontSource with the name '{fontResolverInfo.FaceName}' does not exist.");
            }

            // Each font source already contains its OpenTypeFont.
            // We create a new XGlyphTypeface.
#if CORE
                //glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily, fontSource, fontResolverInfo.StyleSimulations);
                glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                    fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                    fontSource, fontResolvingOptions.StyleSimulations);
#endif
#if GDI
                glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                    fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                    fontSource, fontResolverInfo.StyleSimulations, gdiFont);
#endif
#if WPF
            glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                fontSource, fontResolverInfo.StyleSimulations, wpfTypeface, wpfGlyphTypeface);
#endif
            glyphTypefaceCache.TryAddGlyphTypeface(glyphTypeface);
        }
        finally { Locks.ExitFontManagement(); }
        return glyphTypeface;
    }

    /// <summary>
    /// Gets or creates an XGlyphTypeface.
    /// </summary>
    /// <exception cref="InvalidOperationException">No appropriate font found for family name '{familyName}'.</exception>
    internal static XGlyphTypeface GetOrCreateFrom(string familyName, XFontStyle style, XFontWeight weight, XFontStretch fontStretch,
        XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
    {
        var fontResolvingOptions = new FontResolvingOptions(XFontStyleEx.Regular);

        // Check cache for requested type face.
        string gTfKey = OtKeyHelper.ComputeTypefaceKey(familyName, style.ToOpenTypeStyle(), weight.ToOpenTypeWeight(), fontStretch.ToOpenTypeStretch());
        XGlyphTypeface? glyphTypeface;
        try
        {
            // Lock around TryGetGlyphTypeface and AddGlyphTypeface.
            Locks.EnterFontManagement();

            // Step 1: Already resolved before?

            var glyphTypefaceCache = PsGlobals.Global.Fonts.PSGlyphTypefaceCache;
            if (glyphTypefaceCache.TryGetGlyphTypeface(gTfKey, out glyphTypeface))
            {
                // Just return existing glyph typeface.
                return glyphTypeface;
            }

            // Step 2a: Try to resolve using custom or platform font resolver.

            // PDFsharp 7.0 does not (yet) use the OpenType font registry.
            // It relies on font resolvers.

            // Resolve typeface by FontFactory. If no success, try fallback font resolver.
            FontResolverInfo? fontResolverInfo = null;
            try  // Custom font resolvers may throw an exception.
            {
                // Try custom font resolver without fallback.
                fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, gTfKey, false);
            }
            catch (Exception ex)
            {
                LogErrorBecauseFontResolverThrowsException(familyName, ex);
            }

            if (fontResolverInfo == null)
            {
                // Step 2b: Try to resolve using fallback resolver.

                try  // Custom fallback font resolvers may throw an exception.
                {
                    // Try fallback font resolver.
                    fontResolverInfo = FontFactory.ResolveTypeface(familyName, fontResolvingOptions, gTfKey, true);
                }
                catch (Exception ex)
                {
                    LogErrorBecauseFontResolverThrowsException(familyName, ex);
                }
                //}

                if (fontResolverInfo == null)
                {
                    // No fallback - just stop.
#if CORE
                        if (GlobalFontSettings.FontResolver is null)
                        {
                            throw new InvalidOperationException(
                                $"No appropriate font found for family name '{familyName}'. " +
                                       "Implement IFontResolver and assign to 'GlobalFontSettings.FontResolver' to use fonts. " +
                                       $"See {UrlLiterals.LinkToFontResolving}");
                        }
#endif
#if DEBUG
                    var dump = FontFactory.GetFontCachesState();
#endif
                    throw new InvalidOperationException($"No appropriate font found for family name '{familyName}'.");
                }
            }

            static void LogErrorBecauseFontResolverThrowsException(string name, Exception ex)
                => PdfSharpLogHost.Logger.LogError("A font resolver cannot resolve font family '{familyName}' and throws an exception, " +
                                                   "but it must return null if the font cannot be resolved. Exception text: " + ex.Message, name);
#if GDI
                GdiFont gdiFont = null!;
#endif
#if WPF
            // ReSharper disable once TooWideLocalVariableScope
            // ReSharper disable once RedundantAssignment
            WpfFontFamily? wpfFontFamily = null;
            WpfTypeface? wpfTypeface = null;
            WpfGlyphTypeface? wpfGlyphTypeface = null;
#endif
            // Now the font resolving process is successfully completed.
            // XFontSource and OpenTypeFontSource are loaded.
            // OpenTypeFontSource has created the canonical OpenTypeFont and its OpenTypeFontDescriptor.
#if DEBUG
            // Let’s have a look...
            var cacheDump = FontFactory.GetFontCachesState();
#endif
            // Step 3: Get or create XFontFamily

            // Now create the font family at the first.
            XFontFamily? fontFamily;
            if (fontResolverInfo is PlatformFontResolverInfo platformFontResolverInfo)
            {
                // Case: fontResolverInfo was created by platform font resolver
                // and contains platform specific objects that are reused.
#if CORE
                    // Get or create font family for custom font resolver retrieved font source.
                    fontFamily = XFontFamily.GetOrCreateFontFamily(familyName);
#endif
#if GDI
                    // Reuse GDI+ font from platform font resolver.
                    gdiFont = platformFontResolverInfo.GdiFont;
                    fontFamily = XFontFamily.GetOrCreateFromGdi(gdiFont);
#endif
#if WPF
                // Reuse WPF font family created from platform font resolver.
                wpfFontFamily = platformFontResolverInfo.WpfFontFamily;
                wpfTypeface = platformFontResolverInfo.WpfTypeface;
                wpfGlyphTypeface = platformFontResolverInfo.WpfGlyphTypeface;
                fontFamily = XFontFamily.GetOrCreateFromWpf(wpfFontFamily);
#endif
            }
            else
            {
                // Case: fontResolverInfo was created by a custom font resolver.

                // Get or create font family for custom font resolver retrieved font source.
                fontFamily = XFontFamily.GetOrCreateFontFamily(familyName);
            }

            // We have a valid font resolver info. That means we also have an XFontSource object loaded in the cache.
            // It is cached under the font resolver info face name.

            var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;

            // The font resolver face name maps directly to the font source,
            // regardless of the typeface name that was originally resolved and
            // the underlying real OpenType name.
            //var fontSource = fontSourceCache.GetFontSourceByKey(fontResolverInfo.FaceName);
            if (!fontSourceCache.TryGetFontSource(fontResolverInfo.FaceName, out var fontSource))
            {
                Debug.Assert(false, $"An XFontSource with the name '{fontResolverInfo.FaceName}' does not exist.");
            }

            // Each font source already contains its OpenTypeFont.
            // We create a new XGlyphTypeface.
#if CORE
                //glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily, fontSource, fontResolverInfo.StyleSimulations);
                glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                    fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                    fontSource, fontResolvingOptions.StyleSimulations);
#endif
#if GDI
                glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                    fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                    fontSource, fontResolverInfo.StyleSimulations, gdiFont);
#endif
#if WPF
            glyphTypeface = new XGlyphTypeface(gTfKey, fontFamily,
                fontResolvingOptions.Style, fontResolvingOptions.Weight, fontResolvingOptions.Stretch,
                fontSource, fontResolverInfo.StyleSimulations, wpfTypeface, wpfGlyphTypeface);
#endif
            glyphTypefaceCache.TryAddGlyphTypeface(glyphTypeface);
        }
        finally { Locks.ExitFontManagement(); }
        return glyphTypeface;
    }

    // 
    internal static XGlyphTypeface CreateFrom(OpenTypeGlyphTypeface glyphTypeface) => new XGlyphTypeface(glyphTypeface);

#if GDI
        /// <summary>
        /// Gets or create an XGlyphTypeface from a GDI+ font.
        /// </summary>
        /// <param name="gdiFont">The GDI+ font.</param>
        public static XGlyphTypeface GetOrCreateFromGdi(GdiFont gdiFont)
        {
            XGlyphTypeface? glyphTypeface;
            try
            {
                // Lock around TryGetGlyphTypeface and AddGlyphTypeface.
                Locks.EnterFontManagement();
                string typefaceKey = ComputeGTfKey(gdiFont);
                var glyphTypefaceCache = PsGlobals.Global.Fonts.PSGlyphTypefaceCache;
                if (glyphTypefaceCache.TryGetGlyphTypeface(typefaceKey, out glyphTypeface))
                {
                    // We have the glyph typeface already in cache.
                    return glyphTypeface;
                }

                var fontFamily = XFontFamily.GetOrCreateFromGdi(gdiFont);
                Debug.Assert(fontFamily != null);
                var fontSource = XFontSource.GetOrCreateFromGdi(typefaceKey, gdiFont);
                Debug.Assert(fontSource != null);

                // Check if styles must be simulated.
                XStyleSimulations styleSimulations = XStyleSimulations.None;
                if (gdiFont.Bold && !fontSource.OTFont.os2.IsBold)
                    styleSimulations |= XStyleSimulations.BoldSimulation;
                if (gdiFont.Italic && !fontSource.OTFont.os2.IsItalic)
                    styleSimulations |= XStyleSimulations.ItalicSimulation;

                glyphTypeface = new XGlyphTypeface(typefaceKey, fontFamily,
                    gdiFont.Italic ? XFontStyles.Italic : XFontStyles.Normal,
                    gdiFont.Bold ? XFontWeights.Bold : XFontWeights.Normal,
                    XFontStretches.Normal,
                    fontSource, styleSimulations, gdiFont);
                //var glyphTypefaceCache = PsGlobals.Global.Fonts.GlyphTypefaceCache;
                glyphTypefaceCache.TryAddGlyphTypeface(glyphTypeface);
            }
            finally { Locks.ExitFontManagement(); }

            return glyphTypeface;
        }
#endif

#if WPF
    /// <summary>
    /// Gets or create an XGlyphTypeface from a WPF typeface.
    /// </summary>
    /// <param name="wpfTypeface">The WPF typeface.</param>
    public static XGlyphTypeface? GetOrCreateFromWpf(WpfTypeface wpfTypeface)
    {
        //string typefaceKey = ComputeKey(wpfTypeface);
        //XGlyphTypeface glyphTypeface;
        //if (GlyphTypefaceCache.TryGetGlyphTypeface(typefaceKey, out glyphTypeface))
        //{
        //    // We have the glyph typeface already in cache.
        //    return glyphTypeface;
        //}

        // Lock around TryGetGlyphTypeface and AddGlyphTypeface.
        try
        {
            Locks.EnterFontManagement();

            // Create WPF glyph typeface.
            if (!wpfTypeface.TryGetGlyphTypeface(out var wpfGlyphTypeface))
                return null;

            string typefaceKey = ComputeGtfKey(wpfGlyphTypeface);

#if DEBUG_
                // ReSharper disable UnusedVariable
                string name1 = wpfGlyphTypeface.DesignerNames[FontHelper.CultureInfoEnUs];
                string name2 = wpfGlyphTypeface.FaceNames[FontHelper.CultureInfoEnUs];
                string name3 = wpfGlyphTypeface.FamilyNames[FontHelper.CultureInfoEnUs];
                string name4 = wpfGlyphTypeface.ManufacturerNames[FontHelper.CultureInfoEnUs];
                string name5 = wpfGlyphTypeface.Win32FaceNames[FontHelper.CultureInfoEnUs];
                string name6 = wpfGlyphTypeface.Win32FamilyNames[FontHelper.CultureInfoEnUs];
                // ReSharper restore UnusedVariable
#endif

            var glyphTypefaceCache = PsGlobals.Global.Fonts.PSGlyphTypefaceCache;
            if (glyphTypefaceCache.TryGetGlyphTypeface(typefaceKey, out var glyphTypeface))
            {
                // We have the glyph typeface already in cache.
                return glyphTypeface;
            }

            var fontFamily = XFontFamily.GetOrCreateFromWpf(wpfTypeface.FontFamily);
            var fontSource = XFontSource.GetOrCreateFromWpf(typefaceKey, wpfGlyphTypeface);

            glyphTypeface = new XGlyphTypeface(typefaceKey, fontFamily,
                XFontStyle.FromWpfFontStyle(wpfTypeface.Style),
                XFontWeight.FromOpenTypeWeight(wpfTypeface.Weight.ToOpenTypeWeight()),
                XFontStretch.FromOpenTypeStretch(wpfTypeface.Weight.ToOpenTypeWeight()),
                fontSource,
                (XStyleSimulations)wpfGlyphTypeface.StyleSimulations,
                wpfTypeface, wpfGlyphTypeface);
            glyphTypefaceCache.TryAddGlyphTypeface(glyphTypeface);

            return glyphTypeface;
        }
        finally { Locks.ExitFontManagement(); }
    }
#endif

    /// <summary>
    /// Gets the font family of this glyph typeface.
    /// </summary>
    public XFontFamily FontFamily { get; }

    /// <summary>
    /// Gets the font source of this glyph typeface.
    /// </summary>
    public XFontSource FontSource { get; }

    void Initialize()
    {
        FontName = DisplayName = OtFont.name.FullFontName;

        if (String.IsNullOrEmpty(DisplayName))
        {
            FontName = DisplayName = FamilyName;
            if (!String.IsNullOrEmpty(FaceName))
                DisplayName += " (" + FaceName + ")";
        }
    }

    /// <summary>
    /// Gets the name of the font face. This can be a file name, a URI, or a GUID.
    /// </summary>
    internal string FontName { get; private set; } = null!;  // Former FaceName

    /// <summary>
    /// Gets the English family name of the font, for example "Arial".
    /// </summary>
    //public string FamilyName { get; private set; } = null!;
    public string FamilyName => OtGlyphTypeface.FamilyName;

    /// <summary>
    /// Gets the English subfamily name of the font,
    /// for example 'Bold' or 'Regular'.
    /// </summary>
    /// <remarks>
    /// Prior to PDFsharp 7 this function incorrectly returns the family name.
    /// Starting with PDFsharp 7 it returns the correct value.
    /// This is a breaking change.
    /// </remarks>
    // public string FaceName { get; private set; } = null!;
    public string FaceName => OtGlyphTypeface.FaceName;

    /// <summary>
    /// Gets the English display name of the font,
    /// for example "Arial italic".
    /// </summary>
    public string DisplayName { get; private set; } = null!;  // TODO From OtGlyphTypeface

    /// <summary>
    /// Gets a value indicating whether the font weight is bold.
    /// </summary>
    //public bool IsBold { get; private set; }
    public bool IsBold => OtGlyphTypeface.Weight >= OpenTypeFontWeight.Bold;

    /// <summary>
    /// Gets a value indicating whether the font style is italic.
    /// </summary>
    //public bool IsItalic { get; private set; }
    public bool IsItalic => OtGlyphTypeface.Style == OpenTypeFontStyle.Italic;

    /// <summary>
    /// Gets a value indicating whether the style bold, italic, or both styles must be simulated.
    /// </summary>
    //public XStyleSimulations StyleSimulations { get; }
    public XStyleSimulations StyleSimulations => (XStyleSimulations)OtGlyphTypeface.StyleSimulations;

    /// <summary>
    /// Gets the number of glyphs.
    /// </summary>
    public int GlyphCount => OtGlyphTypeface.GlyphCount;

    internal OpenTypeGlyphTypeface OtGlyphTypeface { get; }

    internal OpenTypeFont OtFont => OtGlyphTypeface.Font;

    internal OpenTypeFontDescriptor OtFontDescriptor => OtGlyphTypeface.FontDescriptor;

    /// <summary>
    /// Gets the suffix of the face name in a PDF font and font descriptor.
    /// The name based on the effective value of bold and italic from the OS/2 table.
    /// </summary>
    string GetFaceNameSuffix()
    {
        // Use naming of Microsoft Word.
        if (IsBold)
            return IsItalic ? ",BoldItalic" : ",Bold";
        return IsItalic ? ",Italic" : "";
    }

    internal string GetBaseName()  // #NFM 
    {
        string name = DisplayName;
        int ich = name.IndexOf("bold", StringComparison.OrdinalIgnoreCase);
        if (ich > 0)
            name = name[..ich] + name.Substring(ich + 4, name.Length - ich - 4);
        ich = name.IndexOf("italic", StringComparison.OrdinalIgnoreCase);
        if (ich > 0)
            name = name[..ich] + name.Substring(ich + 6, name.Length - ich - 6);
        //name = name.Replace(" ", "");
        name = name.Trim();
        name += GetFaceNameSuffix();
        return name;
    }

    internal static string ComputeGlyphTypefaceKey(string fontResolverFaceName, FontResolvingOptions fontResolvingOptions)
    {
        var key = OtKeyHelper.ComputeGlyphTypefaceKey(fontResolverFaceName,
            fontResolvingOptions.IsBold, fontResolvingOptions.IsItalic,
            fontResolvingOptions.MustSimulateBold, fontResolvingOptions.MustSimulateItalic);
        return key;
    }

    internal static string ComputeGlyphTypefaceKey(string fontResolverFaceName, bool isBold, bool isItalic, FontResolverInfo fontResolverInfo)
    {
        var key = OtKeyHelper.ComputeGlyphTypefaceKey(fontResolverFaceName, isBold, isItalic,
            fontResolverInfo.MustSimulateBold, fontResolverInfo.MustSimulateItalic);
        return key;
    }

    /// <summary>
    /// Computes the bijective key for a typeface.
    /// </summary>
    internal static string ComputeGlyphTypefaceKey(string familyName, bool isBold, bool isItalic)
    {
        // TODO: v7.0 Review and test this behavior.
        return ComputeGlyphTypefaceKey(familyName, new FontResolvingOptions(FontHelper.CreateStyle(isBold, isItalic)));
    }

#if GDI
        internal static string ComputeGTfKey(GdiFont gdiFont)
        {
            var name = gdiFont.Name;
            var style = gdiFont.Style;

            var key = OtKeyHelper.ComputeGlyphTypefaceKey(name,
                (style & GdiFontStyle.Italic) == GdiFontStyle.Italic ? OpenTypeFontStyle.Italic : OpenTypeFontStyle.Normal,
                (style & GdiFontStyle.Bold) == GdiFontStyle.Bold ? OpenTypeFontWeight.Bold : OpenTypeFontWeight.Normal,
                OpenTypeFontStretch.Normal, OpenTypeStyleSimulations.None);
            return key;
        }
#endif
#if WPF
    internal static string ComputeGtfKey(WpfGlyphTypeface wpfGlyphTypeface)
    {
        var familyName = wpfGlyphTypeface.FamilyNames[FontHelper.CultureInfoEnUs];
        var style = wpfGlyphTypeface.Style;

        var key = OtKeyHelper.ComputeGlyphTypefaceKey(familyName,
            style == WpfFontStyles.Italic ? OpenTypeFontStyle.Italic :
            style == WpfFontStyles.Oblique ? OpenTypeFontStyle.Oblique : OpenTypeFontStyle.Normal,
            (OpenTypeFontWeight)wpfGlyphTypeface.Weight.ToOpenTypeWeight(),
            (OpenTypeFontStretch)wpfGlyphTypeface.Stretch.ToOpenTypeStretch(),
            (OpenTypeStyleSimulations)wpfGlyphTypeface.StyleSimulations);
        return key;
    }
#endif
    /// <summary>
    /// Gets a string that uniquely identifies an instance of XGlyphTypeface.
    /// </summary>
    internal string GTfKey => OtGlyphTypeface.GTfKey;

    internal string TfKey => OtGlyphTypeface.TfKey;

    internal string StyleKey => OtGlyphTypeface.StyleKey;

#if GDI
        internal GdiFont? GdiFont { get; }
#endif

#if WPF
    internal WpfFontFamily? WpfFontFamily => /*field ??*/ WpfTypeface?.FontFamily;

    internal WpfTypeface? WpfTypeface { get; }

    internal WpfGlyphTypeface? WpfGlyphTypeface { get; }
#endif
    internal void CheckVersion() => PsGlobals.Global.Fonts.CheckVersion(_globalFontStorageVersion);
    readonly int _globalFontStorageVersion = PsGlobals.Global.Fonts.Version;

    /// <summary>
    /// Gets the DebuggerDisplayAttribute text.
    /// </summary>
    // ReSharper disable UnusedMember.Local
    internal string DebuggerDisplay
        // ReSharper restore UnusedMember.Local
        => Invariant($"{FamilyName} - {FaceName} ({FontName})");
}
}

#region WPF documentation
/*
   Properties of WPF

   AdvanceHeights
   Gets the advance heights for the glyphs represented by the GlyphTypeface object.

   AdvanceWidths
   Gets the advance widths for the glyphs represented by the GlyphTypeface object.

   Baseline
   Gets the baseline value for the GlyphTypeface.

   BottomSideBearings
   Gets the distance from bottom edge of the black box to the bottom end of the advance vector for the glyphs represented by the GlyphTypeface object.

   CapsHeight
   Gets the distance from the baseline to the top of an English capital, relative to em size, for the GlyphTypeface object.

   CharacterToGlyphMap
   Gets the nominal mapping of a Unicode code point to a glyph index as defined by the font 'CMAP' table.

   Copyrights
   Gets the copyright information for the GlyphTypeface object.

   Descriptions
   Gets the description information for the GlyphTypeface object.

   DesignerNames
   Gets the designer information for the GlyphTypeface object.

   DesignerUrls
   Gets the designer URL information for the GlyphTypeface object.

   DistancesFromHorizontalBaselineToBlackBoxBottom
   Gets the offset value from the horizontal Western baseline to the bottom of the glyph black box for the glyphs represented by the GlyphTypeface object.

   EmbeddingRights
   Gets the font embedding permission for the GlyphTypeface object.

   FaceNames
   Gets the face name for the GlyphTypeface object.

   FamilyNames
   Gets the family name for the GlyphTypeface object.

   FontUri
   Gets or sets the URI for the GlyphTypeface object.

   GlyphCount
   Gets the number of glyphs for the GlyphTypeface object.

   Height
   Gets the height of the character cell relative to the em size.

   LeftSideBearings
   Gets the distance from the leading end of the advance vector to the left edge of the black box for the glyphs represented by the GlyphTypeface object.

   LicenseDescriptions
   Gets the font license description information for the GlyphTypeface object.

   ManufacturerNames
   Gets the font manufacturer information for the GlyphTypeface object.

   RightSideBearings
   Gets the distance from the right edge of the black box to the right end of the advance vector for the glyphs represented by the GlyphTypeface object.

   SampleTexts
   Gets the sample text information for the GlyphTypeface object.

   Stretch
   Gets the FontStretch value for the GlyphTypeface object.

   StrikethroughPosition
   Gets a value that indicates the distance from the baseline to the strikethrough for the typeface.

   StrikethroughThickness
   Gets a value that indicates the thickness of the strikethrough relative to the font em size.

   Style
   Gets the style for the GlyphTypeface object.

   StyleSimulations
   Gets or sets the StyleSimulations for the GlyphTypeface object.

   Symbol
   Gets a value that indicates whether the GlyphTypeface font conforms to Unicode encoding.

   TopSideBearings
   Gets the distance from the top end of the vertical advance vector to the top edge of the black box for the glyphs represented by the GlyphTypeface object.

   Trademarks
   Gets the trademark notice information for the GlyphTypeface object.

   UnderlinePosition
   Gets the position of the underline in the GlyphTypeface.

   UnderlineThickness
   Gets the thickness of the underline relative to em size.

   VendorUrls
   Gets the vendor URL information for the GlyphTypeface object.

   Version
   Gets the font face version interpreted from the font’s 'NAME' table.

   VersionStrings
   Gets the version string information for the GlyphTypeface object interpreted from the font’s 'NAME' table.

   Weight
   Gets the designed weight of the font represented by the GlyphTypeface object.

   Win32FaceNames
   Gets the Win32 face name for the font represented by the GlyphTypeface object.

   Win32FamilyNames
   Gets the Win32 family name for the font represented by the GlyphTypeface object.

   XHeight
   Gets the Western x-height relative to em size for the font represented by the GlyphTypeface object.
*/
#endregion

namespace PdfSharp.Drawing.Internal
{
    ///// <summary>
    ///// Allows access to internal stuff of XGlyphTypeface without the need to pollute the public interface
    ///// with internal technical stuff.
    ///// </summary>
    //public interface IXGlyphTypefaceInternals
    //{ }

    //public static class XGlyphTypefaceCreator
    //{
    //    public static XGlyphTypeface CreateFromOTGlyphTypeface(OpenTypeGlyphTypeface otGlypeTypeface)
    //        => new(otGlypeTypeface);
    //}
}
