// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using PdfSharp.Diagnostics;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
#if CORE
using PdfSharp.Fonts;
using PdfSharp.Quality;
#endif
using Xunit;
using FluentAssertions;
using PdfSharp.Drawing;

namespace PdfSharp.Tests.Pdf
{
    /// <summary>
    /// Reading pages that do not carry the inheritable attributes of their own, but inherit them
    /// from a node of the page tree.
    /// </summary>
    [Collection("PDFsharp")]
    public class PdfPageInheritanceTests : IDisposable
    {
        public PdfPageInheritanceTests()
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

        [Fact]
        public void Read_pages_that_inherit_their_MediaBox_from_the_page_tree()
        {
            using var stream = new MemoryStream(FileWithInheritedMediaBox("/MediaBox [0 0 595 842]", string.Empty));
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            document.PageCount.Should().Be(2);
            foreach (var page in document.Pages)
            {
                page.Width.Point.Should().BeApproximately(595, 0.01);
                page.Height.Point.Should().BeApproximately(842, 0.01);
                // Everything working with a page expects to find the entry on the page itself.
                page.HasMediaBox.Should().BeTrue();
            }
        }

        [Fact]
        public void A_MediaBox_of_the_page_itself_wins_over_the_inherited_one()
        {
            using var stream = new MemoryStream(
                FileWithInheritedMediaBox("/MediaBox [0 0 595 842]", "/MediaBox [0 0 200 400]"));
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            foreach (var page in document.Pages)
            {
                page.Width.Point.Should().BeApproximately(200, 0.01);
                page.Height.Point.Should().BeApproximately(400, 0.01);
            }
        }

        [Fact]
        public void Read_pages_without_any_MediaBox()
        {
            using var stream = new MemoryStream(FileWithInheritedMediaBox(string.Empty, string.Empty));

            PdfDocument document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            foreach (var page in document.Pages)
            {
                // PDFsharp sets Letter size for pages without MediaBox like Adobe Reader does.
                page.Width.Point.Should().BeApproximately(612, 0.01);
                page.Height.Point.Should().BeApproximately(792, 0.01);
            }
        }

        [Fact]
        public void Import_pages_that_inherit_their_MediaBox_into_another_document()
        {
            using var stream = new MemoryStream(FileWithInheritedMediaBox("/MediaBox [0 0 595 842]", string.Empty));
            using var source = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
            using var target = new PdfDocument();

            foreach (var page in source.Pages)
                target.AddPage(page);

            target.PageCount.Should().Be(2);
            target.Pages[0].Width.Point.Should().BeApproximately(595, 0.01);
            target.Pages[0].Height.Point.Should().BeApproximately(842, 0.01);

            using var merged = new MemoryStream();
            target.Save(merged, false);
            merged.Length.Should().BeGreaterThan(0);
        }

        /// <summary>
        /// Builds a document of two pages with correct offsets, the MediaBox entries placed as given.
        /// </summary>
        /// <param name="nodeEntry">The MediaBox entry of the page tree node, may be empty.</param>
        /// <param name="pageEntry">The MediaBox entry of both pages, may be empty.</param>
        static byte[] FileWithInheritedMediaBox(string nodeEntry, string pageEntry)
        {
            const string content = "q 20 20 200 200 re S Q";
            var objects = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 2 {nodeEntry} >>",
                $"<< /Type /Page /Parent 2 0 R /Resources << >> /Contents 5 0 R {pageEntry} >>",
                $"<< /Type /Page /Parent 2 0 R /Resources << >> /Contents 5 0 R {pageEntry} >>",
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
