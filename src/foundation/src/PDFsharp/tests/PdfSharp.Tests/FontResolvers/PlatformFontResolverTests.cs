// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
#if CORE
using PdfSharp.Quality;
#endif
using Xunit;
using FluentAssertions;
using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

namespace PdfSharp.Tests.FontResolvers
{
    /// <summary>
    /// Tests the PlatformFontResolver.
    /// Note: The PlatformFontResolver of the Core Build can be used under Windows to resolve some standard fonts.
    /// This requires GlobalFontSettings.UseWindowsFontsUnderWindows to be set to true.
    /// But it does not load all fonts from the Windows fonts directory.
    /// </summary>
    [Collection("PDFsharp")]
    public class PlatformFontResolverTests : FontResolverTestsBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(PlatformFontResolverTests));

        [Fact]
        public void Test_PlatformFontResolver_without_WindowsFonts()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);  //???
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // GlobalFontSettings.UseWindowsFontsUnderWindows not set to true.

#if CORE    // Summerized: So font is resolved.

            // No default fonts.
            ((Action)(() => _ = new XFont("Arial", 10))).Should().Throw<InvalidOperationException>();

            // No FFR.
            ((Action)(() => _ = new XFont("Dummy", 10))).Should().Throw<InvalidOperationException>();

            // No CFR.
            ((Action)(() => _ = new XFont("X-Files", 10))).Should().Throw<InvalidOperationException>();

            // No FFR.
            ((Action)(() => _ = new XFont("Segoe UI", 10))).Should().Throw<InvalidOperationException>();
#else
            // Resolved by GDI|WPF.
            new XFont("Arial", 10).Should().NotBeNull();

            // No FFR.
            ((Action)(() => _ = new XFont("Dummy Font", 10))).Should().Throw<InvalidOperationException>();

            // No CFR.
            ((Action)(() => _ = new XFont("XFiles", 10))).Should().Throw<InvalidOperationException>();

            // Resolved by GDI|WPF.
            new XFont("Segoe UI", 10).Should().NotBeNull();
#endif
            var dump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Test_PlatformFontResolver_with_WindowsFonts()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;
#if CORE 
            new XFont("Arial", 10).Should().NotBeNull();

            ((Action)(() => _ = new XFont("Dummy", 10))).Should().Throw<InvalidOperationException>();

            ((Action)(() => _ = new XFont("XFiles", 10))).Should().Throw<InvalidOperationException>();

            ((Action)(() => _ = new XFont("Segoe UI", 10))).Should().Throw<InvalidOperationException>();
#else
            new XFont("Arial", 10).Should().NotBeNull();

            ((Action)(() => _ = new XFont("Dummy Font", 10))).Should().Throw<InvalidOperationException>();

            ((Action)(() => _ = new XFont("XFiles", 10))).Should().Throw<InvalidOperationException>();

            new XFont("Segoe UI", 10).Should().NotBeNull();
#endif
            var dump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Test_PlatformFontResolver_one_Courier_font()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var courierBI = new XFont("courier neW", 10, XFontStyleEx.BoldItalic);

            courierBI.GlyphTypeface.FamilyName.Should().Be("Courier New");
            courierBI.GlyphTypeface.FaceName.Should().Be("Bold Italic");
            courierBI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Courier New");
            courierBI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Bold Italic");

            var family = courierBI.FontFamily;
            family.Name.Should().Be("Courier New");
#if CORE
            // Only one font face loaded.
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#else
            // GDI|WPF
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#endif
#if GDI
            courierBI.GdiFont.Should().NotBeNull();
            family.GdiFamily.Should().NotBeNull();
#endif
#if WPF
            courierBI.WpfTypeface.Should().NotBeNull();
            courierBI.WpfFontFamily.Should().NotBeNull();
            courierBI.GlyphTypeface.WpfGlyphTypeface.Should().NotBeNull();
            family.WpfFamily.Should().NotBeNull();
#endif
            var xxx = family.GetCellAscent(XFontStyleEx.BoldItalic);

            //PdfSharpDiagnostics.CheckAllCaches(1, 1, 0, 1).Should().Be("");

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_PlatformFontResolver_three_Courier_fonts()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var debugHelper = OtGlobals.CreateDebugHelper();

            var courier = new XFont("courier neW", 10, XFontStyleEx.Regular);
            var courierB = new XFont("Courier New", 10, XFontStyleEx.Bold);
            var courierBI = new XFont("courier new", 10, XFontStyleEx.BoldItalic);

            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");
            courier.GlyphTypeface.FaceName.Should().Be("Regular");

            courier.Name.Should().Be("Courier New");

            var family = courier.FontFamily;
            family.Name.Should().Be("Courier New");
#if CORE
            // Three out of four font faces loaded.
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#else
            // GDI|WPF
            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();
#endif
            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //PdfSharpDiagnostics.CheckAllCaches(1, 1, 0, 1).Should().Be("");

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_all_PlatformFontResolver_fonts()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            var times = new XFont("Times New Roman", 10, XFontStyleEx.Regular);
            var timesI = new XFont("Times New Roman", 10, XFontStyleEx.Italic);
            var courier = new XFont("Courier New", 10, XFontStyleEx.Regular);
            var courierI = new XFont("Courier New", 10, XFontStyleEx.Italic);
            var courierB = new XFont("Courier New", 10, XFontStyleEx.Bold);
            var verdana = new XFont("Verdana", 10, XFontStyleEx.Regular);
            var verdanaB = new XFont("Verdana", 10, XFontStyleEx.Bold);
            var verdanaI = new XFont("Verdana", 10, XFontStyleEx.Italic);
            var verdanaBI = new XFont("Verdana", 10, XFontStyleEx.BoldItalic);

            // Lucida is regular. var lucida = new XFont(LucidaName, 10, XFontStyleEx.Italic);
            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            var symbol = new XFont("Symbol", 10, XFontStyleEx.Regular);
            //var wingdings = new XFont(WingdingsName, 10, XFontStyleEx.Regular);

            var arialCount = FontHelper.CountGlyphs(arial);
            var timesCount = FontHelper.CountGlyphs(times);
            var courierCount = FontHelper.CountGlyphs(courier);
            var verdanaCount = FontHelper.CountGlyphs(verdana);

            var lucidaCount = FontHelper.CountGlyphs(lucida);
            var symbolCount = FontHelper.CountGlyphs(symbol);
            //var wingdingsCount = FontHelper.CountGlyphs(wingdings);

            arialCount.Should().BeGreaterThan(3300);
            timesCount.Should().BeGreaterThan(3300);
            courierCount.Should().BeGreaterThan(3100);
            verdanaCount.Should().BeGreaterThan(800);

            lucidaCount.Should().BeGreaterThan(600);
            symbolCount.Should().BeGreaterThan(180);
            //wingdingsCount.Should().BeGreaterThan(180);

            // TODO fontCacheHelper.CheckAllCaches(6, 6, 6, 0, 6).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Test_LucidaConsole_styles()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

// FIXED #warning This works under GDI, but triggers a Debug.Assert under WPF.
            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);

            var lucidaFamily = lucida.FontFamily;
#if CORE
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(false);
#elif GDI
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(true);
#elif WPF
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(false);
#endif

            var lucidaI = new XFont("Lucida Console", 10, XFontStyleEx.Italic);
#if CORE
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(true);
#elif GDI
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(true);
#elif WPF
            lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().Be(false);
#endif
            //var lucidaCount = FontHelper.CountGlyphs(lucida);
            var lucidaCount = lucida.GlyphTypeface.GlyphCount;

            lucidaCount.Should().BeGreaterThan(600);

            //PdfSharpDiagnostics.CheckAllCaches(6, 6, 0, 6).Should().Be("");

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_Resolve_twice()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var arialR1 = new XFont("Arial", 10, XFontStyleEx.Italic);
            var dump1 = PdfSharpDiagnostics.GetFontCachesState();
            PdfSharpDiagnostics.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            var arialR2 = new XFont("Arial", 10, XFontStyleEx.Italic);
            PdfSharpDiagnostics.CheckAllCaches(1, 1, 2, 1).Should().Be("");
            var dump2 = PdfSharpDiagnostics.GetFontCachesState();

            ReferenceEquals(arialR1.GlyphTypeface, arialR2.GlyphTypeface).Should().BeTrue();

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }


        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////



#if CORE
        [Fact]
        public void Core_PlatformFontResolver_test()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            var times = new XFont("Times New Roman", 10, XFontStyleEx.Regular);
            var timesI = new XFont("Times New Roman", 10, XFontStyleEx.Italic);
            var courier = new XFont("Courier New", 10, XFontStyleEx.Regular);
            var courierI = new XFont("Courier New", 10, XFontStyleEx.Italic);
            var courierB = new XFont("Courier New", 10, XFontStyleEx.Bold);
            var verdana = new XFont("Verdana", 10, XFontStyleEx.Regular);
            var verdanaB = new XFont("Verdana", 10, XFontStyleEx.Bold);
            var verdanaI = new XFont("Verdana", 10, XFontStyleEx.Italic);
            var verdanaBI = new XFont("Verdana", 10, XFontStyleEx.BoldItalic);

            // Lucida is regular. var lucida = new XFont(LucidaName, 10, XFontStyleEx.Italic);
            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            var symbol = new XFont("Symbol", 10, XFontStyleEx.Regular);
            //var wingdings = new XFont(WingdingsName, 10, XFontStyleEx.Regular);

            var arialCount = FontHelper.CountGlyphs(arial);
            var timesCount = FontHelper.CountGlyphs(times);
            var courierCount = FontHelper.CountGlyphs(courier);
            var verdanaCount = FontHelper.CountGlyphs(verdana);

            var lucidaCount = FontHelper.CountGlyphs(lucida);
            var symbolCount = FontHelper.CountGlyphs(symbol);
            //var wingdingsCount = FontHelper.CountGlyphs(wingdings);

            arialCount.Should().BeGreaterThan(3300);
            timesCount.Should().BeGreaterThan(3300);
            courierCount.Should().BeGreaterThan(3100);
            verdanaCount.Should().BeGreaterThan(800);

            lucidaCount.Should().BeGreaterThan(600);
            symbolCount.Should().BeGreaterThan(180);
            //wingdingsCount.Should().BeGreaterThan(180);

            // TODO fontCacheHelper.CheckAllCaches(6, 6, 6, 0, 6).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_PlatformFontResolver_case_sensitivity()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var debugHelper = OtGlobals.CreateDebugHelper();

            // The font is "Courier New", but we test "Courier new" here.
            // This font resolver should find "Courier New".
            var courier = new XFont("Courier new", 10, XFontStyleEx.Regular);
            var courierB = new XFont("Courier new", 10, XFontStyleEx.Bold);
            var courierBI = new XFont("Courier new", 10, XFontStyleEx.BoldItalic);

            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");
            courier.GlyphTypeface.FaceName.Should().Be("Regular");

            var family = courier.FontFamily;
            family.Name.Should().Be("Courier New");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
// FIXED #warning THHO4STLA: GDI returns true for Italic, CORE returns false.
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeFalse(); // Not yet loaded.
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var courierI = new XFont("Courier new", 10, XFontStyleEx.Italic);

            family = courier.FontFamily;
            family.Name.Should().Be("Courier New");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue(); // Now it is loaded.
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
#endif

#if GDI || WPF
        [Fact]
        public void NotCore_PlatformFontResolver_test()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // Resolved by GDI or WPF.
            //SegoeUIShouldSucceed();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            var times = new XFont("Times New Roman", 10, XFontStyleEx.Regular);
            var courier = new XFont("Courier New", 10, XFontStyleEx.Regular);
            var verdana = new XFont("Verdana", 10, XFontStyleEx.Regular);

            //var lucida = new XFont(LucidaName, 10, XFontStyleEx.Italic);
            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            var symbol = new XFont("Symbol", 10, XFontStyleEx.Regular);
            var wingdings = new XFont("Wingdings", 10, XFontStyleEx.Regular);

            var arialCount = FontHelper.CountGlyphs(arial);
            var timesCount = FontHelper.CountGlyphs(times);
            var courierCount = FontHelper.CountGlyphs(courier);
            var verdanaCount = FontHelper.CountGlyphs(verdana);

            var lucidaCount = FontHelper.CountGlyphs(lucida);
            var symbolCount = FontHelper.CountGlyphs(symbol);
            var wingdingsCount = FontHelper.CountGlyphs(wingdings);

            arialCount.Should().BeGreaterThan(3300);
            timesCount.Should().BeGreaterThan(3300);
            courierCount.Should().BeGreaterThan(3100);
            verdanaCount.Should().BeGreaterThan(800);

            lucidaCount.Should().BeGreaterThan(600);
            symbolCount.Should().BeGreaterThan(180);
            wingdingsCount.Should().BeGreaterThan(180);

            //fontCacheHelper.CheckAllCaches(8, 8, 8, 8, 8).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
 
        [Fact]
        public void NotCore_Test_PlatformFontResolver_case_sensitivity()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            var debugHelper = OtGlobals.CreateDebugHelper();

            // The font is "Courier New", but we test "Courier new" here.
            // This font resolver should find "Courier New".
            var courier = new XFont("Courier new", 10, XFontStyleEx.Regular);
            var courierB = new XFont("Courier new", 10, XFontStyleEx.Bold);
            var courierBI = new XFont("Courier new", 10, XFontStyleEx.BoldItalic);

            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");
            courier.GlyphTypeface.FaceName.Should().Be("Regular");

            var family = courier.FontFamily;
            family.Name.Should().Be("Courier New");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        //        [Fact]
        //        public void NotCore_LucidaConsole_test()
        //        {
        //            // This test fails under pure Linux and other non-Windows machines.
        //            PdfSharpCore.ResetAll();
        //            //GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        //            //GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

        //            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
        //            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

        //#warning This works under GDI, but triggers a Debug.Assert under WPF.
        //            var lucida = new XFont(LucidaName, 10, XFontStyleEx.Italic);
        //            //var lucida = new XFont(LucidaName, 10, XFontStyleEx.Regular);

        //            var lucidaFamily = lucida.FontFamily;
        //            //lucidaFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().be();

        //            var lucidaCount = FontHelper.CountGlyphs(lucida);
        //            lucidaCount.Should().BeGreaterThan(600);

        //            // TODO fontCacheHelper.CheckAllCaches(6, 6, 6, 0, 6).Should().Be("");

        //            var cacheDump = FontFactory.GetFontCachesState();
        //        }
#endif
    }
}
