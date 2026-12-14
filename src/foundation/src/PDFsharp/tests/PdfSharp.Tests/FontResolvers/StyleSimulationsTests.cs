// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Snippets.Font;
using PdfSharp.Quality;
using PdfSharp.Snippets;
using Xunit;
using FluentAssertions;
using PdfSharp.Pdf;

namespace PdfSharp.Tests.FontResolvers
{
    /// <summary>
    /// Tests the PlatformFontResolver.
    /// </summary>
    [Collection("PDFsharp")]
    public class StyleSimulationsTests : FontResolverTestsBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(StyleSimulationsTests));

        [Fact]
        public void Test_Oblivious_one_style()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;
            GlobalFontSettings.FontResolver = new ExoticFontsFontResolver();

            var debugHelper = OtGlobals.CreateDebugHelper();
            debugHelper.CheckAllCachesEmpty().Should().Be("");

            var obliviousI = new XFont("Oblivious", 10, XFontStyleEx.Italic);

            // The glyph typeface mirrors the requested typeface (if it was requested by a font resolver).
            obliviousI.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousI.GlyphTypeface.FaceName.Should().Be("Italic");
            obliviousI.GlyphTypeface.IsBold.Should().BeFalse();
            obliviousI.GlyphTypeface.IsItalic.Should().BeTrue();
            obliviousI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            // The font face shows the original values from the underlying font file.
            obliviousI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousI.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousI.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            var family = obliviousI.FontFamily;
            family.Name.Should().Be("Oblivious");
            //family... get the typefaces list

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeFalse();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeFalse();
#if GDI
            obliviousI.GdiFont.Should().BeNull();
            family.GdiFamily.Should().BeNull();
#endif
#if WPF
            obliviousI.WpfTypeface.Should().BeNull();
            obliviousI.WpfFontFamily.Should().BeNull();
            obliviousI.GlyphTypeface.WpfGlyphTypeface.Should().BeNull();
            family.WpfFamily.Should().BeNull();
#endif
            var cacheDump = FontFactory.GetFontCachesState();

            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- italic simulated", obliviousI, XBrushes.Black, 10, 100);
            var fullName = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_Oblivious_one_style), true);
            document.Save(fullName);
            PdfFileUtility.ShowDocumentIfDebugging(fullName);
        }

        [Fact]
        public void Test_Oblivious_all_4_styles()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            GlobalFontSettings.FontResolver = new ExoticFontsFontResolver();

            var debugHelper = OtGlobals.CreateDebugHelper();

            var obliviousR = new XFont("Oblivious", 10, XFontStyleEx.Regular);
            var obliviousB = new XFont("Oblivious", 10, XFontStyleEx.Bold);
            var obliviousI = new XFont("Oblivious", 10, XFontStyleEx.Italic);
            var obliviousBI = new XFont("Oblivious", 10, XFontStyleEx.BoldItalic);

            obliviousR.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousR.GlyphTypeface.FaceName.Should().Be("Regular");
            obliviousR.GlyphTypeface.IsBold.Should().BeFalse();
            obliviousR.GlyphTypeface.IsItalic.Should().BeFalse();
            obliviousR.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            obliviousR.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousR.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousR.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousR.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            obliviousB.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousB.GlyphTypeface.FaceName.Should().Be("Bold");
            obliviousB.GlyphTypeface.IsBold.Should().BeTrue();
            obliviousB.GlyphTypeface.IsItalic.Should().BeFalse();
            obliviousB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            obliviousB.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousB.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousB.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousB.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            obliviousI.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousI.GlyphTypeface.FaceName.Should().Be("Italic");
            obliviousI.GlyphTypeface.IsBold.Should().BeFalse();
            obliviousI.GlyphTypeface.IsItalic.Should().BeTrue();
            obliviousI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            obliviousI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousI.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousI.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            obliviousBI.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousBI.GlyphTypeface.FaceName.Should().Be("Bold Italic");
            obliviousBI.GlyphTypeface.IsBold.Should().BeTrue();
            obliviousBI.GlyphTypeface.IsItalic.Should().BeTrue();
            obliviousBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);
            obliviousBI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousBI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousBI.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousBI.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            var family = obliviousR.FontFamily;
            family.Name.Should().Be("Oblivious");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var dump1 = FontFactory.GetFontCachesState();

            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- regular", obliviousR, XBrushes.Black, 20, 100);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- bold simulated", obliviousB, XBrushes.Black, 20, 150);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- italic simulated", obliviousI, XBrushes.Black, 20, 200);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- bold+italic simulated", obliviousBI, XBrushes.Black, 20, 250);
            var fullName = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_Oblivious_all_4_styles), true);
            document.Save(fullName);
            PdfFileUtility.ShowDocumentIfDebugging(fullName);

            var dump2 = FontFactory.GetFontCachesState();
            String.CompareOrdinal(dump1[20..], dump2[20..]).Should().Be(0);
        }

        [Fact]
        public void Test_Oblivious_and_X_Files()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            GlobalFontSettings.FontResolver = new ExoticFontsFontResolver();

            var debugHelper = OtGlobals.CreateDebugHelper();

            var obliviousR = new XFont("Oblivious", 10, XFontStyleEx.Regular);
            var obliviousB = new XFont("Oblivious", 10, XFontStyleEx.Bold);
            var xfilesI = new XFont("XFiles", 10, XFontStyleEx.Italic);
            var xfilesBI = new XFont("XFiles", 10, XFontStyleEx.BoldItalic);

            obliviousR.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousR.GlyphTypeface.FaceName.Should().Be("Regular");
            obliviousR.GlyphTypeface.IsBold.Should().BeFalse();
            obliviousR.GlyphTypeface.IsItalic.Should().BeFalse();
            obliviousR.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.None);
            obliviousR.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousR.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousR.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousR.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            obliviousB.GlyphTypeface.FamilyName.Should().Be("Oblivious");
            obliviousB.GlyphTypeface.FaceName.Should().Be("Bold");
            obliviousB.GlyphTypeface.IsBold.Should().BeTrue();
            obliviousB.GlyphTypeface.IsItalic.Should().BeFalse();
            obliviousB.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldSimulation);
            obliviousB.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("Oblivious font");
            obliviousB.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            obliviousB.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            obliviousB.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            xfilesI.GlyphTypeface.FamilyName.Should().Be("XFiles");
            xfilesI.GlyphTypeface.FaceName.Should().Be("Italic");
            xfilesI.GlyphTypeface.IsBold.Should().BeFalse();
            xfilesI.GlyphTypeface.IsItalic.Should().BeTrue();
            xfilesI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.ItalicSimulation);
            xfilesI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("X-Files");
            xfilesI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            xfilesI.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            xfilesI.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            xfilesBI.GlyphTypeface.FamilyName.Should().Be("XFiles");
            xfilesBI.GlyphTypeface.FaceName.Should().Be("Bold Italic");
            xfilesBI.GlyphTypeface.IsBold.Should().BeTrue();
            xfilesBI.GlyphTypeface.IsItalic.Should().BeTrue();
            xfilesBI.GlyphTypeface.StyleSimulations.Should().Be(XStyleSimulations.BoldItalicSimulation);
            xfilesBI.GlyphTypeface.OtFontDescriptor.FamilyName.Should().Be("X-Files");
            xfilesBI.GlyphTypeface.OtFontDescriptor.SubfamilyName.Should().Be("Regular");
            xfilesBI.GlyphTypeface.OtFontDescriptor.IsBold.Should().BeFalse();
            xfilesBI.GlyphTypeface.OtFontDescriptor.IsItalic.Should().BeFalse();

            var family = obliviousR.FontFamily;
            family.Name.Should().Be("Oblivious");

            family.IsStyleAvailable(XFontStyleEx.Regular).Should().BeTrue();
            family.IsStyleAvailable(XFontStyleEx.Bold).Should().BeTrue();
            //family.IsStyleAvailable(XFontStyleEx.Italic).Should().BeTrue();
            //family.IsStyleAvailable(XFontStyleEx.BoldItalic).Should().BeTrue();

            var xxx = family.GetCellAscent(XFontStyleEx.Bold);

            //debugHelper.CheckAllCaches(1, 1, 1, 0, 1).Should().Be("");

            var dump1 = FontFactory.GetFontCachesState();

            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- regular", obliviousR, XBrushes.Black, 20, 100);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- bold simulated", obliviousB, XBrushes.Black, 20, 150);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- italic simulated", xfilesI, XBrushes.Black, 20, 200);
            gfx.DrawString(Pangrams.SphinxOfQuarz + " -- bold+italic simulated", xfilesBI, XBrushes.Black, 20, 250);
            var fullName = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_Oblivious_and_X_Files), true);
            document.Save(fullName);
            PdfFileUtility.ShowDocumentIfDebugging(fullName);

            var dump2 = FontFactory.GetFontCachesState();
            String.CompareOrdinal(dump1[20..], dump2[20..]).Should().Be(0);
        }
    }
}
