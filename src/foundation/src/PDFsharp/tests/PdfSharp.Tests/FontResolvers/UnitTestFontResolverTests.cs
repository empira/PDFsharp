// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Quality;
using Xunit;
using FluentAssertions;
using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

namespace PdfSharp.Tests.FontResolvers
{
    /// <summary>
    /// Tests the UnitTestFontResolver.
    /// </summary>
    [Collection("PDFsharp")]
    public class UnitTestFontResolverTests : FontResolverTestsBase
    {
        [Fact]
        public void Test_UnitTestFontResolver_Arial_one_style()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            // UnitTestFontResolver is case-sensitive.
            var arialR = new XFont("Arial", 10, XFontStyleEx.Regular);

            arialR.Name.Should().Be("Arial");
            arialR.GlyphTypeface.FamilyName.Should().Be("Arial");
            arialR.GlyphTypeface.FaceName.Should().Be("Regular");
            arialR.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Arial");
            arialR.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            arialR.FontFamily.Name.Should().Be("Arial");

            //PdfSharpDiagnostics.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_UnitTestFontResolver_Arial_two_styles()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            // UnitTestFontResolver is case-sensitive.
            var arialR = new XFont("Arial", 10, XFontStyleEx.Regular);
            var arialI = new XFont("Arial", 10, XFontStyleEx.Italic);

            arialR.Name.Should().Be("Arial");
            arialR.GlyphTypeface.FamilyName.Should().Be("Arial");
            arialR.GlyphTypeface.FaceName.Should().Be("Regular");
            arialR.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Arial");
            arialR.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            arialR.FontFamily.Name.Should().Be("Arial");
            arialR.Name.Should().Be("Arial");

            arialI.GlyphTypeface.FamilyName.Should().Be("Arial");
            arialI.GlyphTypeface.FaceName.Should().Be("Italic");
            arialI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Arial");
            arialI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Italic");
            arialI.FontFamily.Name.Should().Be("Arial");


            arialR.FontFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_UnitTestFontResolver_all_fonts()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);

            arial.GlyphTypeface.FamilyName.Should().Be("Arial");

            // UnitTestFontResolver is case-sensitive.
            var times = new XFont("Times New Roman", 10, XFontStyleEx.Regular);
            times.GlyphTypeface.FamilyName.Should().Be("Times New Roman");

            var courier = new XFont("Courier New", 10, XFontStyleEx.Regular);
            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");

            var verdana = new XFont("Verdana", 10, XFontStyleEx.Regular);
            verdana.GlyphTypeface.FamilyName.Should().Be("Verdana");

            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            lucida.GlyphTypeface.FamilyName.Should().Be("Lucida Console");

            // Test Symbol font because it is a symbol font.
            var symbol = new XFont("Symbol", 10, XFontStyleEx.Regular);
            var symbolB = new XFont("Symbol", 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
            var symbolI = new XFont("Symbol", 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
            var symbolBI = new XFont("Symbol", 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
            symbol.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolB.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolI.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolBI.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbol.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            symbolB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            symbolI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            symbolBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

            // Test Wingdings font because it is a symbol font.
            var winDings = new XFont("Wingdings", 10, XFontStyleEx.Regular);
            var winDingsB = new XFont("Wingdings", 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
            var winDingsI = new XFont("Wingdings", 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
            var winDingsBI = new XFont("Wingdings", 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
            winDings.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsB.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsI.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsBI.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDings.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            winDingsB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            winDingsI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            winDingsBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

            //var arialCount = FontHelper.CountGlyphs(arial);
            //var timesCount = FontHelper.CountGlyphs(times);
            //var courierCount = FontHelper.CountGlyphs(courier);
            //var verdanaCount = FontHelper.CountGlyphs(verdana);
            var arialCount = arial.GlyphTypeface.OtGlyphTypeface.GlyphCount;
            var timesCount = times.GlyphTypeface.OtFontDescriptor.GlyphCount;
            var courierCount = courier.GlyphTypeface.OtFontDescriptor.GlyphCount;
            var verdanaCount = verdana.GlyphTypeface.OtFontDescriptor.GlyphCount;

            arialCount.Should().BeGreaterThan(3300);
            timesCount.Should().BeGreaterThan(3300);
            courierCount.Should().BeGreaterThan(3100);
            verdanaCount.Should().BeGreaterThan(800);

            // Not in UTFR.
            //SegoeUIShouldFail();

            //fontCacheHelper.CheckAllCaches(7, 7, 7, 0, 7).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }















        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////




#if CORE
        [Fact]
        public void Core_Test_UnitTestFontResolver_Arial_one_style()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We use the UnitTestFontResolver.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);

            arial.GlyphTypeface.FamilyName.Should().Be("Arial");
            arial.GlyphTypeface.FaceName.Should().Be("Regular");
            arial.FontFamily.Name.Should().Be("Arial");

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_UnitTestFontResolver_Arial_two_styles()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            //fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We use the UnitTestFontResolver.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arialR = new XFont("Arial", 10, XFontStyleEx.Regular);
            var arialI = new XFont("Arial", 10, XFontStyleEx.Italic);

            arialR.GlyphTypeface.FamilyName.Should().Be("Arial");
            arialR.GlyphTypeface.FaceName.Should().Be("Regular");
            arialR.FontFamily.Name.Should().Be("Arial");

            arialI.GlyphTypeface.FamilyName.Should().Be("Arial");
            arialI.GlyphTypeface.FaceName.Should().Be("Italic");
            arialI.FontFamily.Name.Should().Be("Arial");

            arialR.FontFamily.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        //[Fact]
        //public void Core_UnitTestFontResolver_set()
        //{
        //    PdfSharpCore.ResetAll();
        //    var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
        //    fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

        //    // We set the UnitTestFontResolver to get support for some fonts.
        //    GlobalFontSettings.FontResolver = new UnitTestFontResolver();

        //    var arial = new XFont(ArialName, 10, XFontStyleEx.Regular);
        //    var name = arial.Name;
        //    //ArialShouldSucceed();
        //    arial.XGlyphTypeface.FamilyName.Should().Be("Arial");

        //    var times = new XFont(TimesName, 10, XFontStyleEx.Regular);
        //    times.XGlyphTypeface.FamilyName.Should().Be("Times New Roman");

        //    var courier = new XFont(CourierName, 10, XFontStyleEx.Regular);
        //    courier.XGlyphTypeface.FamilyName.Should().Be("Courier New");

        //    var verdana = new XFont(VerdanaName, 10, XFontStyleEx.Regular);
        //    verdana.XGlyphTypeface.FamilyName.Should().Be("Verdana");

        //    var lucida = new XFont(LucidaName, 10, XFontStyleEx.Regular);
        //    lucida.XGlyphTypeface.FamilyName.Should().Be("Lu/cida Console");

        //    // Test Symbol font because it is a symbol font.
        //    var symbol = new XFont(SymbolName, 10, XFontStyleEx.Regular);
        //    var symbolB = new XFont(SymbolName, 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
        //    var symbolI = new XFont(SymbolName, 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
        //    var symbolBI = new XFont(SymbolName, 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
        //    symbol.XGlyphTypeface.FamilyName.Should().Be("Symbol");
        //    symbolB.XGlyphTypeface.FamilyName.Should().Be("Symbol");
        //    symbolI.XGlyphTypeface.FamilyName.Should().Be("Symbol");
        //    symbolBI.XGlyphTypeface.FamilyName.Should().Be("Symbol");
        //    symbol.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
        //    symbolB.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
        //    symbolI.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
        //    symbolBI.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

        //    // Test Wingdings font because it is a symbol font.
        //    var winDings = new XFont(WingdingsName, 10, XFontStyleEx.Regular);
        //    var winDingsB = new XFont(WingdingsName, 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
        //    var winDingsI = new XFont(WingdingsName, 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
        //    var winDingsBI = new XFont(WingdingsName, 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
        //    winDings.XGlyphTypeface.FamilyName.Should().Be("Wingdings");
        //    winDingsB.XGlyphTypeface.FamilyName.Should().Be("Wingdings");
        //    winDingsI.XGlyphTypeface.FamilyName.Should().Be("Wingdings");
        //    winDingsBI.XGlyphTypeface.FamilyName.Should().Be("Wingdings");
        //    winDings.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
        //    winDingsB.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
        //    winDingsI.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
        //    winDingsBI.XGlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

        //    var arialCount = FontHelper.CountGlyphs(arial);
        //    var timesCount = FontHelper.CountGlyphs(times);
        //    var courierCount = FontHelper.CountGlyphs(courier);
        //    var verdanaCount = FontHelper.CountGlyphs(verdana);
        //    arialCount.Should().BeGreaterThan(3300);
        //    timesCount.Should().BeGreaterThan(3300);
        //    courierCount.Should().BeGreaterThan(3100);
        //    verdanaCount.Should().BeGreaterThan(800);

        //    // Not in UTFR.
        //    //SegoeUIShouldFail();

        //    //fontCacheHelper.CheckAllCaches(7, 7, 7, 0, 7).Should().Be("");

        //    var cacheDump = FontFactory.GetFontCachesState();
        //}
#endif

#if GDI || WPF
        [Fact]
        public void NotCore_Test_UnitTestFontResolver_Arial_one_style()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We use the UnitTestFontResolver.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);

            arial.GlyphTypeface.FamilyName.Should().Be("Arial");
            arial.GlyphTypeface.FaceName.Should().Be("Regular");
            arial.FontFamily.Name.Should().Be("Arial");

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }



        [Fact]
        public void NotCore_UnitTestFontResolver_set()
        {
            PdfSharpCore.ResetAll();
            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // We set the UnitTestFontResolver to get support for some fonts.
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            var name = arial.Name;
            //ArialShouldSucceed();
            arial.GlyphTypeface.FamilyName.Should().Be("Arial");

            var times = new XFont("Times New Roman", 10, XFontStyleEx.Regular);
            times.GlyphTypeface.FamilyName.Should().Be("Times New Roman");

            var courier = new XFont("Courier New", 10, XFontStyleEx.Regular);
            courier.GlyphTypeface.FamilyName.Should().Be("Courier New");

            var verdana = new XFont("Verdana", 10, XFontStyleEx.Regular);
            verdana.GlyphTypeface.FamilyName.Should().Be("Verdana");

            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            lucida.GlyphTypeface.FamilyName.Should().Be("Lucida Console");

            // Test Symbol font because it is a symbol font.
            var symbol = new XFont("Symbol", 10, XFontStyleEx.Regular);
            var symbolB = new XFont("Symbol", 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
            var symbolI = new XFont("Symbol", 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
            var symbolBI = new XFont("Symbol", 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
            symbol.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolB.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolI.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbolBI.GlyphTypeface.FamilyName.Should().Be("Symbol");
            symbol.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            symbolB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            symbolI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            symbolBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

            // Test Wingdings font because it is a symbol font.
            var winDings = new XFont("Wingdings", 10, XFontStyleEx.Regular);
            var winDingsB = new XFont("Wingdings", 10, XFontStyleEx.Bold, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldSimulation);
            var winDingsI = new XFont("Wingdings", 10, XFontStyleEx.Italic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.ItalicSimulation);
            var winDingsBI = new XFont("Wingdings", 10, XFontStyleEx.BoldItalic, XPdfFontOptions.AutomaticEncoding, XStyleSimulations.BoldItalicSimulation);
            winDings.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsB.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsI.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDingsBI.GlyphTypeface.FamilyName.Should().Be("Wingdings");
            winDings.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            winDingsB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            winDingsI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            winDingsBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);

            var arialCount = FontHelper.CountGlyphs(arial);
            var timesCount = FontHelper.CountGlyphs(times);
            var courierCount = FontHelper.CountGlyphs(courier);
            var verdanaCount = FontHelper.CountGlyphs(verdana);
            arialCount.Should().BeGreaterThan(3300);
            timesCount.Should().BeGreaterThan(3300);
            courierCount.Should().BeGreaterThan(3100);
            verdanaCount.Should().BeGreaterThan(800);

            // Not in UTFR.
            //SegoeUIShouldFail();

            //fontCacheHelper.CheckAllCaches(7, 7, 7, 0, 7).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
#endif

        [Fact]
        public void Test_Lucida_Console()
        {
            PdfSharpCore.ResetAll();

            GlobalFontSettings.FontResolver = new UnitTestFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // DEBUG BUG HACK TODO
            var lucida = new XFont("Lucida Console", 10, XFontStyleEx.Regular);
            lucida.GlyphTypeface.FamilyName.Should().Be("Lucida Console");

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
    }
}
