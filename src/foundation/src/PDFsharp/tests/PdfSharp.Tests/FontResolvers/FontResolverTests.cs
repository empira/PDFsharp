// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Snippets.Font;
#if CORE
using PdfSharp.Quality;
#endif
using Xunit;
using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

namespace PdfSharp.Tests.FontResolvers
{
    [Collection("PDFsharp")]
    public class FontResolverTests : FontResolverTestsBase
    {
        [Fact]
        public void Test_ExoticFontsFontResolver_used_as_main_font_resolver()
        {
            PdfSharpCore.ResetAll();
            // Single TTF, bold and italics are simulated.
            GlobalFontSettings.FontResolver = new ExoticFontsFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

#if true  // TODO
            // No FFR.
            //DummyShouldFail();

            //// Resolved in CFR.
            //XFilesShouldSucceed();

            //// PFR not called by CFR.
            //SegoeUIShouldFail();

            //// Arial fails because a font resolver is set and platform font resolver is not called.
            //ArialShouldFail();
            //Func<XFont> createArial = () => new XFont(ArialName, 10, XFontStyleEx.Regular);
            //createArial.Should().Throw<InvalidOperationException>();
#endif

            var xfilesR = new XFont("XFiles", 10, XFontStyleEx.Regular);
            var xfilesB = new XFont("XFiles", 10, XFontStyleEx.Bold);
            var xfilesI = new XFont("XFiles", 10, XFontStyleEx.Italic);
            var xfilesBI = new XFont("XFiles", 10, XFontStyleEx.BoldItalic);
            xfilesR.GlyphTypeface.FontName.Should().Be("X-Files");

            var xfilesCount = FontHelper.CountGlyphs(xfilesR);

            xfilesCount.Should().Be(94);

            fontCacheHelper.CheckAllCaches(1, 1, 8, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void TestXFilesFontResolver1_used_as_main_font_resolver()
        {
            PdfSharpCore.ResetAll();
            // Single TTF, italics are simulated, bold is not simulated.
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverXFilesOnly();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

#if true_  // TODO
            // No FFR.
            DummyShouldFail();

            // Resolved in CFR.
            XFilesShouldSucceed();

            // PFR not called by CFR.
            SegoeUIShouldFail();

            // Arial fails because a font resolver is set and platform font resolver is not called.
            ArialShouldFail();
            Func<XFont> createArial = () => new XFont(ArialName, 10, XFontStyleEx.Regular);
            createArial.Should().Throw<InvalidOperationException>();
#endif

            var xfilesR = new XFont("XFiles", 10, XFontStyleEx.Regular);
            var xfilesB = new XFont("XFiles", 10, XFontStyleEx.Bold);
            var xfilesI = new XFont("XFiles", 10, XFontStyleEx.Italic);
            var xfilesBI = new XFont("XFiles", 10, XFontStyleEx.BoldItalic);
            xfilesR.GlyphTypeface.FontName.Should().Be("X-Files");

            var xfilesCount = FontHelper.CountGlyphs(xfilesR);

            xfilesCount.Should().Be(94);

            fontCacheHelper.CheckAllCaches(1, 1, 8, 1).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }


#if CORE
        [Fact]
        public void Core_TestXFilesFontResolver2_used_as_main_font_resolver()
        {
            // This test fails under pure Linux and other non-Windows machines.
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            // We set a font resolver that calls the platform font resolver for unsupported fonts.
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverWithPlatformFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            //// No FFR.
            //DummyShouldFail();

            //// Resolved in CFR.
            //XFilesShouldSucceed();

            //// PFR called from CFR but cannot resolve.
            //SegoeUIShouldFail();

            // Arial succeeds because custom font resolver calls
            // platform font resolver.
            var arial = new XFont("Arial", 10, XFontStyleEx.Regular);
            arial.GlyphTypeface.FontName.Should().Be("Arial");

            // X-Files resolved by font resolver.
            var xfiles = new XFont("XFiles", 10, XFontStyleEx.Regular);
            xfiles.GlyphTypeface.FontName.Should().Be("X-Files");

            // Dummy fails because it cannot be resolved.
            Func<XFont> createDummy = () => new XFont("Dummy", 10, XFontStyleEx.Regular);
            createDummy.Should().Throw<InvalidOperationException>();

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 3).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
#endif

#if CORE
        [Fact]
        public void Core_TestXFilesFontResolver2_used_as_main_font_resolver_with_fallback()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverWithPlatformFontResolver();
            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // Resolved in FFR.
            //DummyShouldBeReplacedBy("Segoe WP");

            //// Resolved in CFR.
            //XFilesShouldSucceed();

            //// PFR called CFT but cannot resolve Segoe UI so it is resolved by FFR.
            //SegoeUIShouldBeReplacedBy("Segoe WP");

            // X-Files resolved by font resolver.
            var xfiles = new XFont("XFiles", 10, XFontStyleEx.Regular);
            xfiles.GlyphTypeface.FamilyName.Should().Be("XFiles");
            xfiles.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("X-Files");

            // Dummy resolved by fallback font resolver and creates Segoe WP.
            var dummy = new XFont("Dummy", 10, XFontStyleEx.Regular);
            dummy.GlyphTypeface.FamilyName.Should().Be("Dummy");
            dummy.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Segoe WP");

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 5).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
#endif

        [Fact]
        public void TestXFilesFontResolver2_used_as_fallback()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverXFilesOnly();
            GlobalFontSettings.FallbackFontResolver = new TestXFilesFontResolverWithPlatformFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // X-Files resolved by font resolver.
            var xfiles = new XFont("XFiles", 10, XFontStyleEx.Regular);
            xfiles.GlyphTypeface.FamilyName.Should().Be("XFiles");
            xfiles.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("X-Files");

            // Arial fails because fallback font resolver calls platform font resolver,
            // which is illegal.
            Func<XFont> createDummy = () => new XFont("Arial", 10, XFontStyleEx.Regular);
            createDummy.Should().Throw<InvalidOperationException>();

            // Not resolved by CFR and FFR failed because it tries illegally call PFR.
            //DummyShouldFail();

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 2).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void TestXFilesFontResolver3_used_as_main_font_resolver()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverThatThrows();
            //GlobalFontSettings.FallbackFontResolver = new TestXFilesFontResolver2();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            //// Resolved by CFR.
            //XFilesShouldSucceed();

            //// CFR throws exception.
            //ArialShouldFail();

            //// CFR throws exception.
            //DummyShouldFail();

            //fontCacheHelper.CheckAllCaches(1, 1, 1, 0, 2).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void TestXFilesFontResolver3_used_as_main_font_resolver_with_fallback()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.FontResolver = new TestXFilesFontResolverThatThrows();
            GlobalFontSettings.FallbackFontResolver = new FailsafeFontResolver();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            // Resolved by CFR.
            //XFilesShouldSucceed();

            //// CFR throws exception and FFR resolves.
            //ArialShouldBeReplacedBy("Segoe WP");

            //// CFR throws exception and FFR resolves.
            //DummyShouldBeReplacedBy("Segoe WP");

            //fontCacheHelper.CheckAllCaches(2, 2, 2, 0, 5).Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Test_that_non_existent_font_fails()
        {
            PdfSharpCore.ResetAll();

            var fontCacheHelper = new OtGlobals.OpenTypeDebugHelper(OtGlobals.Global.OTFonts);
            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            //// No failsafe font resolver.
            //DummyShouldFail();

            fontCacheHelper.CheckAllCachesEmpty().Should().Be("");

            var cacheDump = FontFactory.GetFontCachesState();
        }
    }
}
