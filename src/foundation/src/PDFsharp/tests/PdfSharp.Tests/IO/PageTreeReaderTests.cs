// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
#if WPF
using System.IO;
#endif
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Quality;
#if CORE
using PdfSharp.Fonts;
#endif
using Xunit;
using FluentAssertions;
using PdfSharp.Diagnostics;

namespace PdfSharp.Tests.IO
{
    [Collection("PDFsharp")]
    public class PageTreeReaderTests : IDisposable
    {
        const string MediaBox = "/MediaBox [0 0 595 842]";

        public PageTreeReaderTests()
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
        public void Read_page_tree_with_node_referencing_itself(PdfDocumentOpenMode openMode)
        {
            // https://github.com/empira/PDFsharp/issues/361
            // Object 3 is a /Pages node that lists itself in its /Kids array.
            var data = CreatePdf(
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Kids [3 0 R] /Count 1 {MediaBox} >>",
                $"<< /Type /Pages /Parent 2 0 R /Kids [4 0 R 3 0 R] /Count 1 {MediaBox} >>",
                $"<< /Type /Page /Parent 3 0 R {MediaBox} >>");

            using var stream = new MemoryStream(data);
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, openMode);
            open.Should().Throw<PdfReaderException>().WithMessage("*cycle*");
        }

        [Theory]
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_page_tree_with_node_referencing_an_ancestor(PdfDocumentOpenMode openMode)
        {
            // https://github.com/empira/PDFsharp/issues/361
            // Object 4 is a /Pages node that lists the root of the page tree in its /Kids array.
            var data = CreatePdf(
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Kids [3 0 R] /Count 1 {MediaBox} >>",
                $"<< /Type /Pages /Parent 2 0 R /Kids [4 0 R] /Count 1 {MediaBox} >>",
                $"<< /Type /Pages /Parent 3 0 R /Kids [5 0 R 2 0 R] /Count 1 {MediaBox} >>",
                $"<< /Type /Page /Parent 4 0 R {MediaBox} >>");

            using var stream = new MemoryStream(data);
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, openMode);
            open.Should().Throw<PdfReaderException>().WithMessage("*cycle*");
        }

        [Theory]
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_page_tree_nested_too_deep(PdfDocumentOpenMode openMode)
        {
            var data = CreateNestedPageTree(5000);

            using var stream = new MemoryStream(data);
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, openMode);
            open.Should().Throw<PdfReaderException>().WithMessage("*nested deeper*");
        }

        [Theory]
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_deeply_nested_valid_page_tree(PdfDocumentOpenMode openMode)
        {
            // Far deeper than any real-world page tree, but still valid.
            const int depth = 500;
            var data = CreateNestedPageTree(depth);

            using var stream = new MemoryStream(data);
            var doc = PdfReader.Open(stream, openMode);
            doc.PageCount.Should().Be(depth);
        }

        [Theory]
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_balanced_page_tree(PdfDocumentOpenMode openMode)
        {
            var data = CreatePdf(
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 3 {MediaBox} >>",
                $"<< /Type /Pages /Parent 2 0 R /Kids [5 0 R 6 0 R] /Count 2 >>",
                $"<< /Type /Pages /Parent 2 0 R /Kids [7 0 R] /Count 1 >>",
                $"<< /Type /Page /Parent 3 0 R {MediaBox} >>",
                $"<< /Type /Page /Parent 3 0 R {MediaBox} >>",
                $"<< /Type /Page /Parent 4 0 R {MediaBox} >>");

            using var stream = new MemoryStream(data);
            var doc = PdfReader.Open(stream, openMode);
            doc.PageCount.Should().Be(3);
        }

        [Theory]
        [InlineData(PdfDocumentOpenMode.Import)]
        [InlineData(PdfDocumentOpenMode.Modify)]
        public void Read_document_created_by_PDFsharp(PdfDocumentOpenMode openMode)
        {
            var doc = new PdfDocument();
            doc.AddPage();
            doc.AddPage();
            doc.AddPage();

            using var stream = new MemoryStream();
            doc.Save(stream, false);
            stream.Position = 0;

            var doc2 = PdfReader.Open(stream, openMode);
            doc2.PageCount.Should().Be(3);
        }

        /// <summary>
        /// Creates a page tree where every /Pages node has one page and one /Pages node as kids,
        /// except the last one, which has one page only.
        /// </summary>
        static byte[] CreateNestedPageTree(int depth)
        {
            // Object 1 is the catalog, objects 2 to depth + 1 are the page tree nodes,
            // objects depth + 2 to 2 * depth + 1 are the pages.
            var objects = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>" };
            for (int level = 0; level < depth; level++)
            {
                int nodeNumber = level + 2;
                int pageNumber = depth + level + 2;
                string parent = level == 0 ? $"{MediaBox}" : $"/Parent {nodeNumber - 1} 0 R";
                string kids = level == depth - 1 ? $"{pageNumber} 0 R" : $"{pageNumber} 0 R {nodeNumber + 1} 0 R";
                objects.Add($"<< /Type /Pages {parent} /Kids [{kids}] /Count {depth - level} >>");
            }
            for (int level = 0; level < depth; level++)
                objects.Add($"<< /Type /Page /Parent {level + 2} 0 R {MediaBox} >>");
            return CreatePdf(objects.ToArray());
        }

        /// <summary>
        /// Creates a PDF file with the specified objects and a valid cross-reference table.
        /// The first object is the catalog.
        /// </summary>
        static byte[] CreatePdf(params string[] objects)
        {
            var pdf = new StringBuilder("%PDF-1.7\n");
            var offsets = new List<int>();
            for (int idx = 0; idx < objects.Length; idx++)
            {
                offsets.Add(pdf.Length);
                pdf.Append($"{idx + 1} 0 obj\n{objects[idx]}\nendobj\n");
            }
            int xrefOffset = pdf.Length;
            pdf.Append($"xref\n0 {objects.Length + 1}\n0000000000 65535 f\r\n");
            foreach (var offset in offsets)
                pdf.Append($"{offset:D10} 00000 n\r\n");
            pdf.Append($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF\n");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }
    }
}
