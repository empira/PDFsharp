// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Snippets.Font;
using PdfSharp.Quality;
using Xunit;
using FluentAssertions;
//using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

namespace PdfSharp.Tests.FontResolvers
{
    [Collection("PDFsharp")]
    public class FailsafeFontResolverTests : FontResolverTestsBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(FailsafeFontResolverTests));

        [Fact]
        public void Test_FailsafeFontResolver_one_style()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new FailsafeFontResolver();
            
            var dummyI = new XFont("Dummy Font", 10, XFontStyleEx.Italic);

            dummyI.Name.Should().Be("Dummy Font");
            dummyI.GlyphTypeface.FamilyName.Should().Be("Dummy Font");
            dummyI.GlyphTypeface.FaceName.Should().Be("Italic");
            dummyI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            dummyI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Segoe WP");
            dummyI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");

            var family = dummyI.FontFamily;
            family.Name.Should().Be("Dummy Font");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeFalse();

            dummyI.GlyphTypeface.FamilyName.Should().Be("Dummy Font");
            dummyI.GlyphTypeface.OtFont.FontDescriptor.FamilyName.Should().Be("Segoe WP");
            dummyI.GlyphTypeface.OtGlyphTypeface.FamilyName.Should().Be("Dummy Font");
#if GDI
            dummyI.GlyphTypeface.GdiFont.Should().BeNull();
            dummyI.FontFamily.GdiFamily.Should().BeNull();
#endif
#if WPF
            dummyI.GlyphTypeface.WpfTypeface.Should().BeNull();
            dummyI.GlyphTypeface.WpfGlyphTypeface.Should().BeNull();
            dummyI.GlyphTypeface.WpfFontFamily.Should().BeNull();
            dummyI.FontFamily.WpfFamily.Should().BeNull();
#endif
            ////PdfSharpDiagnostics.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");
            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_FailsafeFontResolver_Arial_three_styles()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            GlobalFontSettings.FontResolver = new FailsafeFontResolver();

            var arial = new XFont("arial", 10, XFontStyleEx.Regular);
            var arialB = new XFont("arial", 10, XFontStyleEx.Bold);
            var arialBI = new XFont("arial", 10, XFontStyleEx.BoldItalic);

            // The name keeps ‘arial’, because no real font file Arial was loaded.
            arial.GlyphTypeface.FamilyName.Should().Be("arial");
            arial.GlyphTypeface.FaceName.Should().Be("Regular");

            var family = arial.FontFamily;
            family.Name.Should().Be("arial");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            //PdfSharpDiagnostics.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_Resolve_with_same_resolver_info()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new FailsafeFontResolver();

            var dummy1 = new XFont("dummy", 10, XFontStyleEx.Regular);
            var dump1 = PdfSharpDiagnostics.GetFontCachesState();
            PdfSharpDiagnostics.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            var dummy2 = new XFont("dummy", 10, XFontStyleEx.Italic);
            var dump2 = PdfSharpDiagnostics.GetFontCachesState();
            PdfSharpDiagnostics.CheckAllCaches(1, 1, 4, 1).Should().Be("");

            ReferenceEquals(dummy1.GlyphTypeface, dummy2.GlyphTypeface).Should().BeFalse();

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        [Fact]
        public void Core_Test_FailsafeFontResolver_as_fallback_font_resolver()
        {
            PdfSharpCore.ResetAll();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We set the UnitTestFontResolver to get support for some fonts.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            //// Resolved in FFR.
            //DummyShouldBeReplacedBy("Segoe WP");

            //// Resolved in FFR.
            //XFilesShouldBeReplacedBy("Segoe WP");

            //// Resolved in FFR.
            //SegoeUIShouldBeReplacedBy("Segoe WP");

            // UnitTestFontResolver creates Arial.
            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            arial.GlyphTypeface.FontName.Should().Be("Arial");

            // Fallback font resolver creates Segoe WP.
            var dummy = new XFont("Dummy", 10, XFontStyleEx.Regular);
            dummy.GlyphTypeface.FamilyName.Should().Be("Dummy");
            dummy.GlyphTypeface.OtFont.FontDescriptor.FamilyName.Should().Be("Segoe WP");

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 5).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FailsafeFontResolver_case_sensitivity()
        {
            PdfSharpCore.ResetAll();

            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            // The font is "Courier New", but we test "Courier new" here.
            // This font resolver should find "Courier New".

            // TODO 
            // The font is christened ‘Courier new’ here, because the font resolver
            // loads ‘Segoe WP’ and cannot fix the misspelled family name.
            var courier = new XFont("Courier new", 10, XFontStyleEx.Regular);
            var courierB = new XFont("Courier new", 10, XFontStyleEx.Bold);
            var courierBI = new XFont("Courier new", 10, XFontStyleEx.BoldItalic);

#if CORE
            // Name was not corrected.
            courier.GlyphTypeface.FamilyName.Should().Be("Courier new");
#else
            // Name was corrected.
            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");
#endif
            courier.GlyphTypeface.FaceName.Should().Be("Regular");

            var family = courier.FontFamily;
#if CORE
            family.Name.Should().Be("Courier new");
#else
            family.Name.Should().Be("Courier New");
#endif

#if CORE
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse(); // Not yet loaded.
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#else
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#endif

            var courierI = new XFont("Courier New", 10, XFontStyleEx.Italic);

            family = courierI.FontFamily;
#if CORE
            family.Name.Should().Be("Courier new"); // That's the name that was registered first.
#else
            family.Name.Should().Be("Courier New"); // That's the name that was registered first.
#endif
            family = courier.FontFamily;
#if CORE
            family.Name.Should().Be("Courier new");
#else
            family.Name.Should().Be("Courier New");
#endif
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue(); // Now it is loaded.
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            //PropertyInfo property = typeof(XFont).GetProperty("FamilyName",
            //    BindingFlags.Instance | BindingFlags.NonPublic)!;

            string nameI = courierI.FontFamily.Name;
            string name = courier.FontFamily.Name;
            //nameI.Should().Be("Courier New"); // As requested.
#if CORE
            name.Should().Be("Courier new"); // As requested.
#else
            name.Should().Be("Courier New");
#endif
            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //PdfSharpDiagnostics.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = PdfSharpDiagnostics.GetFontCachesState();
        }
//#endif

#if GDI || WPF
        [Fact]
        public void NotCore_Test_FailsafeFontResolver_Blah_one_style()
        {
            PdfSharpCore.ResetAll();

            var debugHelper = OtGlobals.CreateDebugHelper();
            debugHelper.CheckAllCachesEmpty().Should().Be("");

            GlobalFontSettings.FontResolver = new FailsafeFontResolver();

            const string blahFamilyNameFont = "Blah Blah Blah";

            var blahI = new XFont(blahFamilyNameFont, 10, XFontStyleEx.Italic);

           

            var family = blahI.FontFamily;
            family.Name.Should().Be(blahFamilyNameFont);

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeFalse();

            var xxx = family.GetCellAscent(XFontStyleEx.Italic);

            blahI.GlyphTypeface.FamilyName.Should().Be(blahFamilyNameFont);
            blahI.GlyphTypeface.OtFont.FontDescriptor.FamilyName.Should().Be("Segoe WP");
            blahI.GlyphTypeface.OtGlyphTypeface.FamilyName.Should().Be(blahFamilyNameFont);

            ////debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");
            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void NotCore_Test_UnitTestFontResolver_Arial_three_styles()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var debugHelper = OtGlobals.CreateDebugHelper();
            debugHelper.CheckAllCachesEmpty().Should().Be("");

            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            var arialB = new XFont("Arial", 10, XFontStyleEx.Bold);
            var arialBI = new XFont("Arial", 10, XFontStyleEx.BoldItalic);

            arial.GlyphTypeface.FamilyName.Should().Be("Arial");
            arial.GlyphTypeface.FaceName.Should().Be("Regular");

            var family = arial.FontFamily;
            family.Name.Should().Be("Arial");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void NotCore_Test_FailsafeFontResolver_as_fallback_font_resolver()
        {
            PdfSharpCore.ResetAll();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We set the UnitTestFontResolver to get support for some fonts.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            //// Resolved in FFR.
            //DummyShouldBeReplacedBy("Segoe WP");

            //// Resolved in FFR.
            //XFilesShouldBeReplacedBy("Segoe WP");

            //// Resolved in FFR.
            //SegoeUIShouldBeReplacedBy("Segoe WP");

            // UnitTestFontResolver creates Arial.
            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            arial.GlyphTypeface.FontName.Should().Be("Arial");

            // Fallback font resolver creates Segoe WP.
            var dummy = new XFont("Dummy", 10, XFontStyleEx.Regular);
            dummy.GlyphTypeface.FamilyName.Should().Be("Dummy");
            dummy.GlyphTypeface.OtFont.FontDescriptor.FamilyName.Should().Be("Segoe WP");

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 5).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
#endif

        [Fact]
        public void TestXFilesFontResolver1_used_as_main_font_resolver_with_fallback()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverXFilesOnly();
            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            //// Resolved in FFR.
            //var xxx = new XFont(DummyFontName, 10, XFontStyleEx.Regular);

            //DummyShouldBeReplacedBy("Segoe WP");

            //// Resolved in CFR.
            //XFilesShouldSucceed();

            //// PFR not called by CFR.
            //SegoeUIShouldBeReplacedBy("Segoe WP");

            // Arial fails not no because of fallback font resolver
            // but was resolved as Segoe WP.
            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            arial.GlyphTypeface.FontName.Should().Be("Segoe WP");

            // X-Files resolved by font resolver.
            var xfiles = new XFont("XFiles", 10, XFontStyleEx.Regular);
            xfiles.GlyphTypeface.FontName.Should().Be("X-Files");

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 7).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
    }
}
