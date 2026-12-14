// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PdfSharp.Diagnostics;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.OpenType.Tests;
using PdfSharp.Quality;
using Xunit;

namespace PdfSharp.OpenType.Tests.Caching
{
    public class CacheTests : OpenTypeTestBase
    {
        public CacheTests()
        {
            PdfSharpCore.ResetAll();
            _fontsRegistry = new OpenTypeFontRegistry();
            WindowsFonts.RegisterArialTimesCourier(ref _fontsRegistry);
            //_gec.OTFontRegistry = registry;
        }

        [Fact]
        public void Test_font_sources()
        {
            var state = OtGlobals.Global.OTFonts.OTFontSourceCache.GetFontSourceCacheState();
            var dump = PdfSharpDiagnostics.GetFontCachesState();
        }

        [Fact]
        public void Test_font_families()
        {
            var families = _fontsRegistry.GetFamilies();
            families.Count.Should().Be(3);
        }

        [Fact]
        public void Test_font_faces()
        {
            var state = OtGlobals.Global.OTFonts.OTFontCache.GetFontCacheState();
        }

        [Fact]
        public void Test_glyph_typefaces()
        {
            var timesR =
                _fontsRegistry.ResolveTypeface("Times", OpenTypeFontStyle.Normal, OpenTypeFontWeight.Normal, OpenTypeFontStretch.Normal);
            timesR.Should().NotBeNull();
            timesR.FamilyName.Should().Be("Times");
            timesR.FontDescriptor.FamilyName.Should().Be("Times New Roman");

            _fontsRegistry.ResolveTypeface("Dummy Font", OpenTypeFontStyle.Normal, OpenTypeFontWeight.Normal, OpenTypeFontStretch.Normal).Should().BeNull();
        }

        [Fact]
        public void Test_all_caches()
        {
            var state = OtGlobals.Global.GetCacheState();
        }

        readonly OpenTypeFontRegistry _fontsRegistry;
    }
}
