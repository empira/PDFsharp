// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using FluentAssertions;
using PdfSharp.Internal.OpenType;
using PdfSharp.OpenType.Tests;
using PdfSharp.Quality;
using Xunit;

namespace PdfSharp.OpenType.Tests.FontSources
{
    public class FontSourceBasicTests : OpenTypeTestBase
    {
        [Fact]
        public void Test_read_one_NotoSans_font()
        {
            string? path = IOUtility.GetAssetsPath("fonts/Noto/Noto_Sans/static");
            if (path == null)
                return;
            var notoSansPath = Path.Combine(path, "NotoSans-Regular.ttf");

            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var bytes = File.ReadAllBytes(notoSansPath);
            var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);

            var descriptor = fontSource.OTFont.FontDescriptor;
            descriptor.FamilyName.Should().Be("Noto Sans");
            descriptor.SubfamilyName.Should().Be("Regular");

            descriptor.FamilyName.Should().Be("Noto Sans");
            descriptor.SubfamilyName.Should().Be("Regular");
            descriptor.FontStyle.Should().Be(OpenTypeFontStyle.Normal);
            descriptor.FontWeight.Should().Be(OpenTypeFontWeight.Normal);
            descriptor.FontStretch.Should().Be(OpenTypeFontStretch.Normal);


            OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
            var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.FontDescriptor.FamilyName);
            //var glyphTypeface = fontSource.OTFont.GlyphTypeface;
            //family.TryAddGlyphTypeface(glyphTypeface);
            //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
            //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);

            //var fontFace = new OpenTypeFont(fontSource);
            //OpenTypeFontSource.c
            stopwatch.Stop();
            var ms = stopwatch.ElapsedMilliseconds;

            var state = OtGlobals.Global.GetCacheState();
        }

        [Fact]
        public void Test_read_three_NotoSans_font()
        {
            string? path = IOUtility.GetAssetsPath("fonts/Noto/Noto_Sans/static");
            if (path == null)
                return;

            // NotoSansRegular
            {
                var notoSansRegularPath = Path.Combine(path, "NotoSans-Regular.ttf");
                var notoSansItalicPath = Path.Combine(path, "NotoSans-Bold.ttf");
                var notoSansBoldItalicPath = Path.Combine(path, "NotoSans-BoldItalic.ttf");

                var bytes = File.ReadAllBytes(notoSansRegularPath);
                var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);

                var descriptor = fontSource.OTFont.FontDescriptor;
                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Regular");

                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Regular");
                descriptor.FontStyle.Should().Be(OpenTypeFontStyle.Normal);
                descriptor.FontWeight.Should().Be(OpenTypeFontWeight.Normal);
                descriptor.FontStretch.Should().Be(OpenTypeFontStretch.Normal);

                OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
                var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.FontDescriptor.FamilyName);
                //var glyphTypeface = fontSource.OTFont.GlyphTypeface;
                //family.TryAddGlyphTypeface(glyphTypeface);
                //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
                //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);
            }

            // NotoSansItalic
            {
                var notoSansItalicPath = Path.Combine(path, "NotoSans-Bold.ttf");

                var bytes = File.ReadAllBytes(notoSansItalicPath);
                var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);

                var descriptor = fontSource.OTFont.FontDescriptor;
                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Bold");

                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Bold");
                descriptor.FontStyle.Should().Be(OpenTypeFontStyle.Normal);
                descriptor.FontWeight.Should().Be(OpenTypeFontWeight.Bold);
                descriptor.FontStretch.Should().Be(OpenTypeFontStretch.Normal);

                OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
                var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.FontDescriptor.FamilyName);
                //var glyphTypeface = fontSource.OTFont.GlyphTypeface;
                //family.TryAddGlyphTypeface(glyphTypeface);
                //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
                //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);
            }

            // NotoSansBoldItalic
            {
                var notoSansBoldItalicPath = Path.Combine(path, "NotoSans-BoldItalic.ttf");

                var bytes = File.ReadAllBytes(notoSansBoldItalicPath);
                var fontSource = OpenTypeFontSource.GetOrCreateFrom(bytes);

                var descriptor = fontSource.OTFont.FontDescriptor;
                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Bold Italic");

                descriptor.FamilyName.Should().Be("Noto Sans");
                descriptor.SubfamilyName.Should().Be("Bold Italic");
                descriptor.FontStyle.Should().Be(OpenTypeFontStyle.Italic);
                descriptor.FontWeight.Should().Be(OpenTypeFontWeight.Bold);
                descriptor.FontStretch.Should().Be(OpenTypeFontStretch.Normal);

                OtGlobals.Global.OTFonts.OTFontSourceCache.CacheFontSource(fontSource);
                var family = OtGlobals.Global.OTFonts.OTFontFamilyCache.GetOrAddFontFamily(fontSource.OTFont.FontDescriptor.FamilyName);
                //var glyphTypeface = fontSource.OTFont.GlyphTypeface;
                //family.TryAddGlyphTypeface(glyphTypeface);
                //var glyphIndex = glyphTypeface.OTFontDescriptor.GlyphIndicesFromCodePoints(['X']);
                //var width = glyphTypeface.OTFontDescriptor.GlyphIndexToWidth(glyphIndex[0].GlyphIndex);
            }

            var state = OtGlobals.Global.GetCacheState();
        }
    }
}
