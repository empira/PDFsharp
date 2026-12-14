// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using FluentAssertions;
using PdfSharp.Internal.OpenType;
using PdfSharp.OpenType.Tests;
using PdfSharp.Quality;
using Xunit;

namespace PdfSharp.OpenType.Tests.GlyphTypefaces
{
    public class GlyphTypefaceBasicTests : OpenTypeTestBase
    {
        [Fact]
        public void Test_read_Arial()
        {
            var gtfArial = new OpenTypeGlyphTypeface(ArialUri, OpenTypeStyleSimulations.None);

            //OpenTypeFontFamily .GetOrCreateFontFamily(gtfArial .f)

            //string? path = IOUtility.GetAssetsPath("fonts/Noto/Noto_Sans/static");
            //if (path == null)
            //    return;
            //var notoSansPath = Path.Combine(path, "NotoSans-Regular.ttf");

            //var stopwatch = new Stopwatch();
            //stopwatch.Start();
            //var bytes = File.ReadAllBytes(notoSansPath);
            //var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);

            //var descriptor = fontSource.OTFont.OTFontDescriptor;
            //descriptor.FamilyName.Should().Be("Noto Sans");
            //descriptor.FaceName.Should().Be("Regular");

            //descriptor.OTFamilyName.Should().Be("Noto Sans");
            //descriptor.OTSubfamilyName.Should().Be("Regular");
            //descriptor.OTFontStyle.Should().Be(OpenTypeFontStyle.Normal);
            //descriptor.OTFontWeight.Should().Be(OpenTypeFontWeight.Normal);
            //descriptor.OTFontStretch.Should().Be(OpenTypeFontStretch.Normal);


            //OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
            //var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.OTFontDescriptor.FamilyName);
            //var glyphTypeface = fontSource.OTFont.GetCanonicalGlyphTypeface();
            //family.AddFontFace(glyphTypeface);
            //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
            //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);

            ////var fontFace = new OpenTypeFont(fontSource);
            ////OpenTypeFontSource.c
            //stopwatch.Stop();
            //var ms = stopwatch.ElapsedMilliseconds;

            var state = OtGlobals.Global.GetCacheState();
        }
        
        [Fact]
        public void Test_read_Arial2()
        {
            var gtfArial = new OpenTypeGlyphTypeface(ArialUri, OpenTypeStyleSimulations.None);
            var gtfArial2 = new OpenTypeGlyphTypeface(ArialUri, OpenTypeStyleSimulations.None);

            var openTypeGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArial);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArial2);

            var x = gtfArial.GTfKey;

            var state = OtGlobals.Global.GetCacheState();
        }

        [Fact]
        public void Test_read_all_Arial_faces()
        {
            var gtfArial = new OpenTypeGlyphTypeface(ArialUri, OpenTypeStyleSimulations.None);
            var gtfArialBlack = new OpenTypeGlyphTypeface(ArialBlackUri, OpenTypeStyleSimulations.None);
            var gtfArialBold = new OpenTypeGlyphTypeface(ArialItalicUri, OpenTypeStyleSimulations.None);
            var gtfArialItalic = new OpenTypeGlyphTypeface(ArialBoldUri, OpenTypeStyleSimulations.None);
            var gtfArialBoldItalic = new OpenTypeGlyphTypeface(ArialBoldItalicUri, OpenTypeStyleSimulations.None);

            var openTypeGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArial);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArialBlack);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArialBold);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArialItalic);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfArialBoldItalic);

            var x = gtfArial.GTfKey;

            var state = OtGlobals.Global.GetCacheState();
        }

        [Fact]
        public void Test_read_Arial_and_Times()
        {
            var gtfArial = new OpenTypeGlyphTypeface(ArialUri, OpenTypeStyleSimulations.None);
            var gtfArialBlack = new OpenTypeGlyphTypeface(ArialBlackUri, OpenTypeStyleSimulations.None);
            var gtfArialBold = new OpenTypeGlyphTypeface(ArialItalicUri, OpenTypeStyleSimulations.None);
            var gtfArialItalic = new OpenTypeGlyphTypeface(ArialBoldUri, OpenTypeStyleSimulations.None);
            var gtfArialBoldItalic = new OpenTypeGlyphTypeface(ArialBoldItalicUri, OpenTypeStyleSimulations.None);

            var gtfTimes = new OpenTypeGlyphTypeface(TimesNewRomanUri, OpenTypeStyleSimulations.None);
            var gtfTimesBold = new OpenTypeGlyphTypeface(TimesNewRomanBoldUri, OpenTypeStyleSimulations.None);
            var gtfTimesItalic = new OpenTypeGlyphTypeface(TimesNewRomanItalicUri, OpenTypeStyleSimulations.None);
            var gtfTimesBoldItalic = new OpenTypeGlyphTypeface(TimesNewRomanBoldItalicUri, OpenTypeStyleSimulations.None);

            var openTypeGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfTimes);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfTimesBold);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfTimesItalic);
            openTypeGlyphTypefaceCache.TryAddGlyphTypeface(gtfTimesBoldItalic);

            var x = gtfArial.GTfKey;

            var state = OtGlobals.Global.GetCacheState();
        }
    }
}
