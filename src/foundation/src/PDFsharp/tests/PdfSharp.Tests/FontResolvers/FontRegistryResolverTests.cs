// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Snippets.Font;
using PdfSharp.Quality;
using Xunit;
using FluentAssertions;
using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

#if true_
namespace PdfSharp.Tests.FontResolvers
{
    [Collection("PDFsharp")]
    public class FontRegistryResolverTests : FontResolverTestsBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(FontRegistryResolverTests));

#if CORE
        [Fact]
        public void Core_Test_FontRegistryResolver_one_arial_font()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            debugHelper.CheckAllCaches(1, 1, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            var xArialRegular = new XFont("Arial", 10);

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_three_arial_fonts()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));
            debugHelper.CheckAllCaches(3, 3, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            arialItalic.AddToCaches();
            arialBoldItalic.AddToCaches();
            debugHelper.CheckAllCaches(3, 3, 6, 1).Should().Be("");

            var xArialRegular = new XFont("Arial", 10);
            var xArialItalic = new XFont("Arial", 10, XFontStyleEx.Italic);
            var xArialBoldItalic = new XFont("Arial", 10, XFontStyleEx.BoldItalic);

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_separate_arial_font_families()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBold));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));

            var arialNarrowRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowRegular));
            var arialNarrowBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBold));
            var arialNarrowItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowItalic));
            var arialNarrowBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBoldItalic));

            var ariaBlack = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.AriaBlack));
            var arialRoundedBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRoundedBold));

            var cacheDump = FontFactory.GetFontCachesState();
            //debugHelper.CheckAllCaches(10, 10, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            //debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            cacheDump = FontFactory.GetFontCachesState();

            var xArialRegular = new XFont("Arial", 10);
            // TODO
            //var xArialNarrowBold = new XFont("Arial Narrow", 10,XFontStyles.Normal, XFontWeights.Normal,XFontStretches.Condensed);

            cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_merged_arial_font_families()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();
            var registry = new OpenTypeFontsRegistry();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBold));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));
            registry.RegisterGlyphTypeface(arialRegular);
            registry.RegisterGlyphTypeface(arialBold);
            registry.RegisterGlyphTypeface(arialItalic);
            registry.RegisterGlyphTypeface(arialBoldItalic);

            var arialNarrowRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowRegular));
            var arialNarrowBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBold));
            var arialNarrowItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowItalic));
            var arialNarrowBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBoldItalic));
            registry.RegisterGlyphTypeface(arialNarrowRegular, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowBold, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowItalic, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowBoldItalic, "Arial");

            var ariaBlack = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.AriaBlack));
            registry.RegisterGlyphTypeface(arialRegular, "Arial", null,
                null, null, null, OpenTypeStyleSimulations.None);

            var arialRoundedBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRoundedBold));
            registry.RegisterGlyphTypeface(arialRoundedBold);

            var cacheDump = FontFactory.GetFontCachesState();
            //debugHelper.CheckAllCaches(10, 10, 0, 0).Should().Be("");

            //debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            cacheDump = FontFactory.GetFontCachesState();

            var xArialRegular = new XFont("Arial", 10);
            //var xArialNarrowBold = new XFont("Arial", 10, XFontStyles.Normal, XFontWeights.Normal, XFontStretches.Condensed);

            cacheDump = FontFactory.GetFontCachesState();
        }
#endif

#if GDI || WPF
        [Fact]
        public void Core_Test_FontRegistryResolver_one_arial_font()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            debugHelper.CheckAllCaches(1, 1, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            var xArialRegular = new XFont("Arial", 10);

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_three_arial_fonts()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));
            debugHelper.CheckAllCaches(3, 3, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            arialItalic.AddToCaches();
            arialBoldItalic.AddToCaches();
            debugHelper.CheckAllCaches(3, 3, 6, 1).Should().Be("");

            var xArialRegular = new XFont("Arial", 10);
            var xArialItalic = new XFont("Arial", 10, XFontStyleEx.Italic);
            var xArialBoldItalic = new XFont("Arial", 10, XFontStyleEx.BoldItalic);

            var cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_separate_arial_font_families()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBold));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));

            var arialNarrowRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowRegular));
            var arialNarrowBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBold));
            var arialNarrowItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowItalic));
            var arialNarrowBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBoldItalic));

            var ariaBlack = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.AriaBlack));
            var arialRoundedBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRoundedBold));

            var cacheDump = FontFactory.GetFontCachesState();
            //debugHelper.CheckAllCaches(10, 10, 0, 0).Should().Be("");

            arialRegular.AddToCaches();
            //debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            cacheDump = FontFactory.GetFontCachesState();

            var xArialRegular = new XFont("Arial", 10);
            var xArialNarrowBold = new XFont("Arial Narrow", 10);

            cacheDump = FontFactory.GetFontCachesState();
        }

        [Fact]
        public void Core_Test_FontRegistryResolver_merged_arial_font_families()
        {
            PdfSharpCore.ResetAll();
            var debugHelper = OtGlobals.CreateDebugHelper();

            GlobalFontSettings.FontResolver = new FontRegistryFontsFontResolver();
            var registry = new OpenTypeFontsRegistry();

            var arialRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRegular));
            var arialBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBold));
            var arialItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialItalic));
            var arialBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialBoldItalic));
            registry.RegisterGlyphTypeface(arialRegular);
            registry.RegisterGlyphTypeface(arialBold);
            registry.RegisterGlyphTypeface(arialItalic);
            registry.RegisterGlyphTypeface(arialBoldItalic);

            var arialNarrowRegular = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowRegular));
            var arialNarrowBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBold));
            var arialNarrowItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowItalic));
            var arialNarrowBoldItalic = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialNarrowBoldItalic));
            registry.RegisterGlyphTypeface(arialNarrowRegular, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowBold, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowItalic, "Arial");
            registry.RegisterGlyphTypeface(arialNarrowBoldItalic, "Arial");

            var ariaBlack = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.AriaBlack));
            registry.RegisterGlyphTypeface(arialRegular, "Arial", null,
                null, null, null, OpenTypeStyleSimulations.None);

            var arialRoundedBold = new OpenTypeGlyphTypeface(new Uri(WindowsFontsPath + WindowsFonts.ArialRoundedBold));
            registry.RegisterGlyphTypeface(arialRoundedBold);

            var cacheDump = FontFactory.GetFontCachesState();
            //debugHelper.CheckAllCaches(10, 10, 0, 0).Should().Be("");

            //debugHelper.CheckAllCaches(1, 1, 2, 1).Should().Be("");

            cacheDump = FontFactory.GetFontCachesState();

            var xArialRegular = new XFont("Arial", 10);
            var xArialNarrowBold = new XFont("Arial", 10, XFontStyles.Normal, XFontWeights.Normal, XFontStretches.Condensed);

            cacheDump = FontFactory.GetFontCachesState();
        }
#endif

    }
}
#endif
