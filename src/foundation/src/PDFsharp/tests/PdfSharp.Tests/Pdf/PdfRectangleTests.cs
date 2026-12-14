// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
#if CORE
using PdfSharp.Fonts;
using PdfSharp.Quality;
#endif
using Xunit;
using FluentAssertions;

namespace PdfSharp.Tests.Pdf
{
    /// <summary>
    /// Reading page boxes given by a pair of corners other than lower left and upper right.
    /// PDF 2.0, 7.9.5 allows any two diagonally opposite corners; viewers display such pages.
    /// </summary>
    [Collection("PDFsharp")]
    public class PdfRectangleTests : IDisposable
    {
        public PdfRectangleTests()
        {
            PdfSharpCore.ResetAll();
#if CORE
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();
#endif
        }

        public void Dispose()
        {
            PdfSharpCore.ResetAll();
        }

        [Theory]
        [InlineData("0 842 595 0")]
        [InlineData("595 0 0 842")]
        [InlineData("595 842 0 0")]
        public void Read_the_page_size_from_a_media_box_with_swapped_corners(string mediaBox)
        {
            using var stream = new MemoryStream(FileWithPageBoxes($"/MediaBox [{mediaBox}]"));

            using var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            var page = document.Pages[0];
            page.Width.Point.Should().BeApproximately(595, 0.01);
            page.Height.Point.Should().BeApproximately(842, 0.01);
            page.MediaBox.X1.Should().Be(0);
            page.MediaBox.Y1.Should().Be(0);
        }

        [Fact]
        public void Read_a_crop_box_with_swapped_corners_from_lower_left_to_upper_right()
        {
            using var stream = new MemoryStream(FileWithPageBoxes("/MediaBox [0 0 595 842] /CropBox [585 832 10 10]"));

            using var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            var cropBox = document.Pages[0].CropBox;
            cropBox.X1.Should().Be(10);
            cropBox.Y1.Should().Be(10);
            cropBox.X2.Should().Be(585);
            cropBox.Y2.Should().Be(832);
        }

        [Fact]
        public void Draw_on_a_page_whose_media_box_has_swapped_corners()
        {
            using var stream = new MemoryStream(FileWithPageBoxes("/MediaBox [0 842 595 0]"));
            using var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            using (var gfx = XGraphics.FromPdfPage(document.Pages[0], XGraphicsPdfPageOptions.Append))
                gfx.DrawRectangle(XPens.Black, 10, 10, 50, 50);

            using var saved = new MemoryStream();
            document.Save(saved, false);
            saved.Length.Should().BeGreaterThan(0);
        }

        /// <summary>
        /// Builds a document of one page with correct offsets, whose page dictionary carries the given boxes.
        /// </summary>
        static byte[] FileWithPageBoxes(string boxes)
        {
            const string content = "q 20 20 200 200 re S Q";
            var objects = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                $"<< /Type /Page /Parent 2 0 R {boxes} /Resources << >> /Contents 4 0 R >>",
                $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"
            };

            var file = new StringBuilder("%PDF-1.4\n");
            var offsets = new int[objects.Length];
            for (var i = 0; i < objects.Length; i++)
            {
                offsets[i] = file.Length;
                file.Append(i + 1).Append(" 0 obj\n").Append(objects[i]).Append("\nendobj\n");
            }

            var xref = file.Length;
            file.Append("xref\n0 ").Append(objects.Length + 1).Append('\n');
            file.Append("0000000000 65535 f \n");
            foreach (var offset in offsets)
                file.Append(offset.ToString("D10")).Append(" 00000 n \n");
            file.Append("trailer\n<< /Size ").Append(objects.Length + 1).Append(" /Root 1 0 R >>\n");
            file.Append("startxref\n").Append(xref).Append("\n%%EOF\n");

            // Every byte counts for the offsets, so map each character to one byte.
            return Encoding.GetEncoding(28591).GetBytes(file.ToString());
        }
    }
}
