// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using PdfSharp.Drawing;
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
    /// <summary>
    /// Reading files whose cross-reference table no longer describes the file, because a producer
    /// app rewrote parts of it without adjusting 'startxref' and the offsets in the table.
    /// </summary>
    [Collection("PDFsharp")]
    public class XRefRecoveryTests : IDisposable
    {
        public XRefRecoveryTests()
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

        /// <summary>Maps every byte to a character of its own, so all offsets are preserved.</summary>
        static readonly Encoding Raw = Encoding.GetEncoding(28591);

        [Fact]
        public void Read_file_with_all_object_offsets_shifted()
        {
            // A comment in front of the first object shifts every offset in the table and 'startxref'.
            var data = InsertBehindHeader(CreateDocument(compressed: true), "% shifted by a producer app");

            using var stream = new MemoryStream(data);
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            document.PageCount.Should().Be(2);
            document.Info.Title.Should().Be("Recovery test");
        }

        [Fact]
        public void Read_file_with_grown_content_stream()
        {
            // This is what the files of issue #2979 look like: a stream grew, so its '/Length', the
            // offsets of all following objects and 'startxref' are stale at the same time.
            var data = InsertInContentStream(CreateDocument(compressed: false), "% content added by a producer app");

            using var stream = new MemoryStream(data);
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            document.PageCount.Should().Be(2);
            document.Info.Title.Should().Be("Recovery test");

            // The stale '/Length' must not truncate the stream: the inserted comment and the
            // drawing operators behind it both have to survive.
            var content = string.Empty;
            foreach (var item in document.Pages[0].Contents)
                content += Raw.GetString(item.Stream!.Value);
            content.Should().Contain("% content added by a producer app");
            content.TrimEnd().Should().EndWith("Q");
        }

        [Fact]
        public void Read_file_with_shifted_offsets_reports_the_original_problem_if_recovery_is_off()
        {
            var data = InsertBehindHeader(CreateDocument(compressed: true), "% shifted by a producer app");
            var options = new PdfReaderOptions { RecoverBrokenCrossReferenceTable = false };

            using var stream = new MemoryStream(data);
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, PdfDocumentOpenMode.Modify, options);

            open.Should().Throw<Exception>();
        }

        [Fact]
        public void Read_intact_file_is_not_affected()
        {
            var data = CreateDocument(compressed: true);

            using var stream = new MemoryStream(data);
            var document = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            document.PageCount.Should().Be(2);
            document.Info.Title.Should().Be("Recovery test");
        }

        static byte[] CreateDocument(bool compressed)
        {
            var document = new PdfDocument();
            document.Options.CompressContentStreams = compressed;
            document.Info.Title = "Recovery test";

            for (var page = 0; page < 2; page++)
            {
                using var gfx = XGraphics.FromPdfPage(document.AddPage());
                // Any drawing, so that the page has a content stream to grow.
                gfx.DrawLine(XPens.Black, 20, 20, 200, 200);
            }

            using var stream = new MemoryStream();
            document.Save(stream, false);
            return stream.ToArray();
        }

        static byte[] InsertBehindHeader(byte[] data, string text)
        {
            var file = Raw.GetString(data);
            var behindHeader = file.IndexOf('\n') + 1;
            return Raw.GetBytes(file.Insert(behindHeader, text + "\n"));
        }

        static byte[] InsertInContentStream(byte[] data, string text)
        {
            var file = Raw.GetString(data);

            // A comment is valid inside a content stream and does not change what is drawn.
            var content = file.IndexOf("q\n", StringComparison.Ordinal);
            content.Should().BeGreaterThan(0, "the document should hold an uncompressed content stream");

            return Raw.GetBytes(file.Insert(content, text + "\n"));
        }
    }
}
