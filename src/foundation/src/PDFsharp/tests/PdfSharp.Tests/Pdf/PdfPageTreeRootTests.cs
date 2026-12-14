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

namespace PdfSharp.Tests.Pdf
{
    /// <summary>
    /// Reading documents whose catalog refers to a page instead of the root of the page tree.
    /// Produced e.g. by "PDF Compressor 8.5" (Foxit FXPDFA 1.2); viewers display such files.
    /// </summary>
    [Collection("PDFsharp")]
    public class PdfPageTreeRootTests : IDisposable
    {
        public PdfPageTreeRootTests()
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
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_the_pages_when_the_catalog_refers_to_a_page_of_the_tree(PdfDocumentOpenMode openMode)
        {
            using var stream = new MemoryStream(FileWithCatalogReferringToPage());

            using var document = PdfReader.Open(stream, openMode);

            document.PageCount.Should().Be(2);
            document.Pages[0].Width.Point.Should().BeApproximately(595, 0.01);
        }

        [Fact]
        public void Import_the_pages_when_the_catalog_refers_to_a_page_of_the_tree()
        {
            using var stream = new MemoryStream(FileWithCatalogReferringToPage());
            using var source = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
            using var target = new PdfDocument();

            foreach (var page in source.Pages)
                target.AddPage(page);

            target.PageCount.Should().Be(2);
            using var merged = new MemoryStream();
            target.Save(merged, false);
            merged.Length.Should().BeGreaterThan(0);
        }

        /// <summary>
        /// Builds a document of two pages with correct offsets, whose catalog names the first page
        /// as /Pages. The real root of the page tree is only reachable through /Parent.
        /// </summary>
        static byte[] FileWithCatalogReferringToPage()
        {
            const string content = "q 20 20 200 200 re S Q";
            var objects = new[]
            {
                "<< /Type /Catalog /Pages 3 0 R >>",
                "<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 2 /MediaBox [0 0 595 842] >>",
                "<< /Type /Page /Parent 2 0 R /Resources << >> /Contents 5 0 R >>",
                "<< /Type /Page /Parent 2 0 R /Resources << >> /Contents 5 0 R >>",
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
