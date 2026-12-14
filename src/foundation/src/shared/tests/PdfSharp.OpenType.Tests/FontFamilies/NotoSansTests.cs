// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using FluentAssertions;
using PdfSharp.Internal.OpenType;
using PdfSharp.OpenType.Tests;
using PdfSharp.Quality;
using Xunit;

namespace PdfSharp.OpenType.Tests.FontFamilies
{
    public class NotoSansTests : OpenTypeTestBase
    {
        [Fact]
        public void Test_read_folder()
        {
            string? path = IOUtility.GetAssetsPath("fonts/Noto/Noto_Sans/static");
            if (path == null)
                return;

            var files = Directory.GetFiles(path);
            files.Length.Should().Be(72);

            GC.Collect();
            var stopwatch = new Stopwatch();
#if NET472
            var allocCurrent = GC.GetTotalMemory(true);
#else
            var allocCurrent = GC.GetTotalAllocatedBytes(true);
#endif
            stopwatch.Start();
            foreach (var file in files)
            {
                var bytes = File.ReadAllBytes(file);
                var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);
                OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
                var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.FontDescriptor.FamilyName);

                //var glyphTypeface = fontSource.OTFont.GlyphTypeface;
                //family.TryAddGlyphTypeface(glyphTypeface);
                //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
                //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);

                //var fontFace = new OpenTypeFont(fontSource);
                //OpenTypeFontSource.c
            }
            stopwatch.Stop();
#if NET472
            var allocNow = GC.GetTotalMemory(true);
#else
            var allocNow = GC.GetTotalAllocatedBytes(true);
#endif
            var allocated = allocNow - allocCurrent;
            var ms = stopwatch.ElapsedMilliseconds;

            var state = OtGlobals.Global.GetCacheState();
        }
    }
}
