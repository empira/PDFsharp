// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Diagnostics;
using System.Globalization;
using System.Text;
#if WPF
using System.IO;
#endif
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using PdfSharp.Quality;
#if CORE
using PdfSharp.Fonts;
#endif
using Xunit;
using FluentAssertions;
using PdfSharp.Diagnostics;

#if PDFSHARP_DEBUG
using static PdfSharp.Diagnostics.DebugBreakHelper;
#endif

namespace PdfSharp.Tests.IO
{
    [Collection("PDFsharp")]
    public class ReaderTests : IDisposable
    {
        public ReaderTests()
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
        public void Read_empty_file()
        {
            var data = Array.Empty<byte>();
            using var stream = new MemoryStream(data);

            // A file with 0 bytes is not valid and an exception should occur.
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, PdfDocumentOpenMode.Modify);
            open.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public async Task Read_file_with_unterminated_hex_string_after_startxref()
        {
            // From https://github.com/empira/PDFsharp/issues/266
            // The value after 'startxref' is an unterminated hex string. This caused an endless loop.
            var pdf = CreateMinimalPdf(null);
            pdf = pdf.Substring(0, pdf.LastIndexOf("startxref", StringComparison.Ordinal)) + "startxref\n<9293\n%%EOF";
            using var stream = new MemoryStream(Encoding.ASCII.GetBytes(pdf));

            // ReSharper disable once AccessToDisposedClosure
            var task = Task.Run(() => PdfReader.Open(stream, PdfDocumentOpenMode.Import));
            var completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10)));
            completed.Should().BeSameAs(task, "the parser must not hang at EOF");

            Func<Task> open = () => task;
            await open.Should().ThrowAsync<PdfReaderException>();
        }

        [Fact]
        public async Task Read_file_with_cyclic_trailer_Prev()
        {
            // The /Prev entry of the trailer points to its own cross-reference table. This caused an endless loop.
            var pdf = CreateMinimalPdf("/Prev {xref}");
            using var stream = new MemoryStream(Encoding.ASCII.GetBytes(pdf));

            // ReSharper disable once AccessToDisposedClosure
            var task = Task.Run(() => PdfReader.Open(stream, PdfDocumentOpenMode.Import));
            var completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10)));
            completed.Should().BeSameAs(task, "the parser must not loop through a cyclic /Prev chain");

            var doc = await task;
            doc.PageCount.Should().Be(1);
        }

        /// <summary>
        /// Creates a minimal one-page PDF file. "{xref}" in additionalTrailerEntries is replaced by the position of the cross-reference table.
        /// </summary>
        static string CreateMinimalPdf(string? additionalTrailerEntries)
        {
            var objects = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] >>"
            };
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int>();
            for (int idx = 0; idx < objects.Length; idx++)
            {
                offsets.Add(pdf.Length);
                pdf.Append(Invariant($"{idx + 1} 0 obj\n{objects[idx]}\nendobj\n"));
            }
            var xref = pdf.Length;
            pdf.Append(Invariant($"xref\n0 {objects.Length + 1}\n0000000000 65535 f\r\n"));
            foreach (var offset in offsets)
                pdf.Append(Invariant($"{offset:D10} 00000 n\r\n"));
            var trailerEntries = (additionalTrailerEntries ?? "").Replace("{xref}", Invariant($"{xref}"));
            pdf.Append(Invariant($"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R {trailerEntries} >>\n"));
            pdf.Append(Invariant($"startxref\n{xref}\n%%EOF\n"));
            return pdf.ToString();
        }

        [Fact]
        public void Read_invalid_file()
        {
            var data = new byte[32];
            for (int i = 0; i < data.Length; i++)
                data[i] = (byte)(33 + i);

            using var stream = new MemoryStream(data);

            // A file with 32 random bytes is not valid and an exception should occur.
            // ReSharper disable once AccessToDisposedClosure
            Action open = () => PdfReader.Open(stream, PdfDocumentOpenMode.Modify);
            open.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void Write_and_read_test()
        {
            var doc = new PdfDocument();
            doc.AddPage();
            doc.Info.Author = "empira";
            doc.Info.Title = "Test";

            using var stream = new MemoryStream();
            doc.Save(stream, false);
            stream.Position = 0;
            stream.Length.Should().BeGreaterThan(0);

            var doc2 = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            using var stream2 = new MemoryStream();
            doc2.Save(stream2, false);
            stream2.Position = 0;
            stream2.Length.Should().BeGreaterThan(0);

            var doc3 = PdfReader.Open(stream2, PdfDocumentOpenMode.Modify);

            using var stream3 = new MemoryStream();
            doc3.Save(stream3, false);
            stream3.Position = 0;
            stream3.Length.Should().BeGreaterThan(0);

            doc3.Info.Author.Should().Be("empira");
            doc3.Info.Title.Should().Be("Test");
        }

        [Fact]
        public void Read_reals_and_integers_test()
        {
            // Checks Lexer::ScanNumber with various number formats.
            var doc = new PdfDocument();
            var page = doc.AddPage();
            doc.Info.Author = "empira";
            doc.Info.Title = "Test";

            // Now add many different numbers for testing.
            var dict = new PdfDictionary(doc);
            var array = new PdfArray(doc);
            array.Elements.Add(new PdfLiteral("-32768"));
            array.Elements.Add(new PdfLiteral("-2147483648")); // Int32
            array.Elements.Add(new PdfLiteral("-2147483649")); // Int64
            array.Elements.Add(new PdfLiteral("-2147483648.0")); // Real
            array.Elements.Add(new PdfLiteral("-2147483649.0"));
            array.Elements.Add(new PdfLiteral("-2147483648."));
            array.Elements.Add(new PdfLiteral("-2147483649."));
            array.Elements.Add(new PdfLiteral(".123"));
            array.Elements.Add(new PdfLiteral("-.456"));
            array.Elements.Add(new PdfLiteral("-2147483648.123"));
            array.Elements.Add(new PdfLiteral("-2147483649.123"));
            array.Elements.Add(new PdfLiteral("123.4567890123456789"));
            array.Elements.Add(new PdfLiteral("1234567890.1234567890"));
            // This line causes an error message in Adobe Reader. array.Elements.Add(new PdfLiteral("12345678901234567890.12345678901234567890"));
            array.Elements.Add(new PdfLiteral("-9223372036854775808")); // Int64
            doc.Internals.AddObject(dict);

            page.Resources.Elements["/NumberTest"] = array;

#if true_
            // Create a file for debugging.
            using var stream = new FileStream("$temp$$$.pdf", FileMode.Create);
#else
            // Use a memory stream for speed.
            using var stream = new MemoryStream();
#endif
            doc.Save(stream, false);
            stream.Position = 0;
            stream.Length.Should().BeGreaterThan(0);

            var doc2 = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            // Now check if the numbers are correct.
            page = doc2.Pages[0];
            var array2 = page.Resources.Elements["/NumberTest"] as PdfArray;
            Debug.Assert(array2 != null, nameof(array2) + " != null");
            for (int x = 0; x < array2!.Elements.Count; ++x)
            {
                var item1 = array.Elements[x];
                var item2 = array2.Elements[x];
                var num2 = Double.Parse(item1.ToString()!, CultureInfo.InvariantCulture);
                if (item2 is PdfInteger intValue)
                {
                    num2.Should().Be(intValue.Value);
                }
                else if (item2 is PdfLongInteger longValue)
                {
                    num2.Should().Be(longValue.Value);
                }
                else if (item2 is PdfReal realValue)
                {
                    num2.Should().Be(realValue.Value);
                }
                else
                {
                    1.Should().Be(2, "Should not come here!");
                }
            }

            using var stream2 = new MemoryStream();
            doc2.Save(stream2, false);
            stream2.Position = 0;
            stream2.Length.Should().BeGreaterThan(0);

            var doc3 = PdfReader.Open(stream2, PdfDocumentOpenMode.Modify);

            using var stream3 = new MemoryStream();
            doc3.Save(stream3, false);
            stream3.Position = 0;
            stream3.Length.Should().BeGreaterThan(0);

            doc3.Info.Author.Should().Be("empira");
            doc3.Info.Title.Should().Be("Test");
        }

        [Fact]
        public void Custom_properties_test()
        {
            // Checks custom properties with non-ASCII chars.
            var doc = new PdfDocument();
            var page = doc.AddPage();
            doc.Info.Author = "empira";
            doc.Info.Title = "Test";
#if true
            var properties = doc.Info.Elements;
            properties.SetString("/Test", "Test");
            properties.SetString("/UmlautTestÄÖÜäöüß", "UmlautTestÄÖÜäöüß");
            properties.SetString("/ÖÇŞİĞÜüğişçö", "ÖÇŞİĞÜüğişçö");
            properties.SetString("/فثسف", "فثسف");
            properties.SetString(@"/é£½€¨´", @"é£½€¨´");
            properties.SetString("/A#20B", "A#20B");
            properties.SetString("/A B", "A B");
            properties.SetString("/A()B", "A()B");
            properties.SetString("/A<>B", "A<>B");
            properties.SetString("/A<<>>B", "A<<>>B");
            properties.SetString("/AÀÁÂÃÄÅÆÇÈÉÊËB", "AÀÁÂÃÄÅÆÇÈÉÊËB");
            properties.SetString("/🖕 🦄 🦂 🍇 🍆 ☕ 🚂 🛸 ☁ ☢ ♌ ♏ ✅ ☑ ✔ ™ 🆒", "🖕 🦄 🦂 🍇 🍆 ☕ 🚂 🛸 ☁ ☢ ♌ ♏ ✅ ☑ ✔ ™ 🆒");
            properties.SetString("/✓✔✅🐛👌🆗", "✓✔✅🐛👌🆗");
#endif
            using var stream = new MemoryStream();
            doc.Save(stream, false);
            stream.Position = 0;
            stream.Length.Should().BeGreaterThan(0);

            var doc2 = PdfReader.Open(stream, PdfDocumentOpenMode.Modify);

            using var stream2 = new MemoryStream();
            doc2.Save(stream2, false);
            stream2.Position = 0;
            stream2.Length.Should().BeGreaterThan(0);

            var doc3 = PdfReader.Open(stream2, PdfDocumentOpenMode.Modify);

            using var stream3 = new MemoryStream();
            doc3.Save(stream3, false);
            stream3.Position = 0;
            stream3.Length.Should().BeGreaterThan(0);

            doc3.Info.Author.Should().Be("empira");
            doc3.Info.Title.Should().Be("Test");

            var doc4 = PdfReader.Open(stream3, PdfDocumentOpenMode.Modify);
            var filename = PdfFileUtility.GetTempPdfFullFileName("unittests/pdfsharp/IO/Custom_properties");
            doc4.Save(filename);
            PdfFileUtility.ShowDocumentIfDebugging(filename);
        }

        [Fact]
        public void Read_and_modify_PDF_file_PageOrientation_test()
        {
            // This test creates all 8 possible variations of A4 pages.
            // Step 1 draws a red frame around the page.
            // Step 2 draws a narrower, yellow frame around the page.
            // Step 3 draws a narrow, green frame around the page.
            // All frames should be visible after step 3 and should be around the edges of the pages.
            var document = new PdfDocument();

            // There are 4 possible values for rotation and 2 options for orientation.
            // We create 8 pages to cover all cases.
            for (int i = 0; i < 8; ++i)
            {
                var page = document.AddPage();
                page.Size = PageSize.A4;
                page.Rotate = i % 4 * 90;
                page.Orientation = (i / 4) switch
                {
                    0 => PageOrientation.Portrait,
                    1 => PageOrientation.Landscape,
                    _ => throw new ArgumentOutOfRangeException()
                };
                DrawPageFrame(page, XColors.Red, 20,
                    $"Page {i + 1} - Rotate {page.Rotate} - Orientation {page.Orientation}");
            }

            // Save the document…
            string filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationTestStep1");
            document.Save(filename);

            // Read the document from step 1.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            for (int i = 0; i < 8; ++i)
            {
                var page = document.Pages[i];
#if true_  // can be deleted now
                // Modifying the PDF works with this hack.
                page.Orientation = PageOrientation.Portrait; // Always set "Portrait" for imported pages.
#endif
                DrawPageFrame(page, XColors.Yellow, 10);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationTestStep2");
            document.Save(filename);

            // Read the document from step 2.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            for (int i = 0; i < 8; ++i)
            {
                var page = document.Pages[i];
                DrawPageFrame(page, XColors.Green, 5);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationTestStep3");
            document.Save(filename);

            static void DrawPageFrame(PdfPage page, XColor color, Int32 width, string? label = null)
            {
                // Draw a frame around the page. Add an optional label.
                using var gfx = XGraphics.FromPdfPage(page);
                var pen = new XPen(XColors.OrangeRed, 10) { LineCap = XLineCap.Round };
                gfx.DrawLine(pen, 0, 0, 200, 200);
                gfx.DrawRectangle(new XPen(color, width), new XRect(0, 0, page.Width.Point, page.Height.Point));
                if (!String.IsNullOrWhiteSpace(label))
                {
                    var font = new XFont("Verdana", 10, XFontStyleEx.Regular);
                    gfx.DrawString(label ?? "", font, XBrushes.Firebrick, 20, 20);
                }
            }
        }

        [Fact]
        public void Read_and_modify_PDF_file_CustomPageSize_PageOrientation_test()
        {
            // This test creates all 8 possible variations of 14 cm by 16 cm pages.
            // Step 1 draws a red frame around the page.
            // Step 2 draws a narrower, yellow frame around the page.
            // Step 3 draws a narrow, green frame around the page.
            // All frames should be visible after step 3 and should be around the edges of the pages.
            var document = new PdfDocument();

            // There are 4 possible values for rotation and 2 options for orientation.
            // We create 8 pages to cover all cases.
            for (int i = 0; i < 8; ++i)
            {
                var page = document.AddPage();
                page.Width = XUnit.FromCentimeter(14);
                page.Height = XUnit.FromCentimeter(16);
                page.Rotate = i % 4 * 90;
                page.Orientation = (i / 4) switch
                {
                    0 => PageOrientation.Portrait,
                    1 => PageOrientation.Landscape,
                    _ => throw new ArgumentOutOfRangeException()
                };
                DrawPageFrame(page, XColors.Red, 20,
                    $"Page {i + 1} - Rotate {page.Rotate} - Orientation {page.Orientation}");

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -20);
                DrawFooter(page, XBrushes.Red, box, "After creation " + i);
            }

            // Save the document…
            string filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestStep1");
            document.Save(filename);

            // Read the document from step 1.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            for (int i = 0; i < 8; ++i)
            {
                var page = document.Pages[i];
                var width = page.MediaBox.Width;
                var height = page.MediaBox.Height;

                width.Should().BeApproximately(page.Width.Point, 2);
                height.Should().BeApproximately(page.Height.Point, 2);

                DrawPageFrame(page, XColors.Yellow, 10);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -30);
                DrawFooter(page, XBrushes.Yellow, box, "After import " + i);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestStep2");
            document.Save(filename);

            //ShouldBreak1 = true;
            // Read the document from step 2.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            for (int i = 0; i < 8; ++i)
            {
                var page = document.Pages[i];
                DrawPageFrame(page, XColors.Green, 5);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -40);
                DrawFooter(page, XBrushes.Green, box, "After second import " + i);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestStep3");
            document.Save(filename);
            //ShouldBreak1 = false;

            // Read the document from step 3.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Import);
            var doc2 = new PdfDocument();
            for (int i = 0; i < 8; ++i)
            {
                var page0 = document.Pages[i];
                var page = doc2.AddPage(page0);

                var width = page.MediaBox.Width;
                var height = page.MediaBox.Height;

                width.Should().BeApproximately(page.Width.Point, 2);
                height.Should().BeApproximately(page.Height.Point, 2);

                DrawPageFrame(page, XColors.LimeGreen, 2);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -50);
                DrawFooter(page, XBrushes.LimeGreen, box, "After page import " + i);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestStep4");
            doc2.Save(filename);
            static void DrawPageFrame(PdfPage page, XColor color, Int32 width, string? label = null)
            {
                // Draw a frame around the page. Add an optional label.
                using var gfx = XGraphics.FromPdfPage(page);
                var pen = new XPen(XColors.OrangeRed, 10) { LineCap = XLineCap.Round };
                gfx.DrawLine(pen, 0, 0, 200, 200);
                gfx.DrawRectangle(new XPen(color, width), new XRect(0, 0, page.Width.Point, page.Height.Point));
                if (!String.IsNullOrWhiteSpace(label))
                {
                    var font = new XFont("Verdana", 10, XFontStyleEx.Regular);
                    gfx.DrawString(label ?? "", font, XBrushes.Firebrick, 20, 20);
                }
            }

            static void DrawFooter(PdfPage page, XBrush color, XRect box, string footer)
            {
                // Draw a frame around the page. Add an optional label.
                using var gfx = XGraphics.FromPdfPage(page);
                var font = new XFont("Verdana", 10, XFontStyleEx.Regular);
                var format = XStringFormats.BottomCenter;
                gfx.DrawString(footer, font, color, box, format);
            }
        }

        [Fact]  // Merge with test above
        public void Read_and_modify_PDF_file_CustomPageSize_PageOrientation_test_NT()  // PDFsharp/NT
        {
            // Simplified version of the test above to find dead object exception.
            // StL / 25-02-02
            // This test creates all 8 possible variations of 14 cm by 16 cm pages.
            // Step 1 draws a red frame around the page.
            // Step 2 draws a narrower, yellow frame around the page.
            // Step 3 draws a narrow, green frame around the page.
            // All frames should be visible after step 3 and should be around the edges of the pages.
            var document = new PdfDocument();

            // There are 4 possible values for rotation and 2 options for orientation.
            // We create 8 pages to cover all cases.
            const int pageCount = 2;
            for (int i = 0; i < pageCount; ++i)
            {
                var page = document.AddPage();
                page.Width = XUnit.FromCentimeter(14);
                page.Height = XUnit.FromCentimeter(16);
                page.Rotate = i % 4 * 90;
                page.Orientation = (i / 4) switch
                {
                    0 => PageOrientation.Portrait,
                    1 => PageOrientation.Landscape,
                    _ => throw new ArgumentOutOfRangeException()
                };
                DrawPageFrame(page, XColors.Red, 20,
                    $"Page {i + 1} - Rotate {page.Rotate} - Orientation {page.Orientation}");

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -20);
                DrawFooter(page, XBrushes.Red, box, "After creation " + i);
            }

            // Save the document…
            string filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestNTStep1");
            document.Save(filename);

            // Read the document from step 1.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            var a1 = document.Catalog.Elements["/Pages"];
            var a2 = a1.As<PdfReference>().Value;
            var a3 = a2.As<PdfDictionary>().Elements["/Kids"];

            //ShouldBreak5 = false;
            for (int i = 0; i < pageCount; ++i)
            {
                var page = document.Pages[i];
                var width = page.MediaBox.Width;
                var height = page.MediaBox.Height;

                width.Should().BeApproximately(page.Width.Point, 2);
                height.Should().BeApproximately(page.Height.Point, 2);

                DrawPageFrame(page, XColors.Yellow, 10);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -30);
                DrawFooter(page, XBrushes.Yellow, box, "After import " + i);
            }
            //ShouldBreak5 = false;

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestNTStep2");
            document.Save(filename);

            //ShouldBreak1 = false;
            // Read the document from step 2.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Modify);
            for (int i = 0; i < pageCount; ++i)
            {
                var page = document.Pages[i];
                DrawPageFrame(page, XColors.Green, 5);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -40);
                DrawFooter(page, XBrushes.Green, box, "After second import " + i);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestNTStep3");
            document.Save(filename);
            //ShouldBreak1 = false;

            // Read the document from step 3.
            document = PdfReader.Open(filename, PdfDocumentOpenMode.Import);
            var doc2 = new PdfDocument();
            for (int i = 0; i < pageCount; ++i)
            {
                var page0 = document.Pages[i];
                var page = doc2.AddPage(page0);

                var width = page.MediaBox.Width;
                var height = page.MediaBox.Height;

                width.Should().BeApproximately(page.Width.Point, 2);
                height.Should().BeApproximately(page.Height.Point, 2);

                DrawPageFrame(page, XColors.LimeGreen, 2);

                var box = new XRect(0, 0, page.Width.Point, page.Height.Point);
                box.Inflate(0, -50);
                DrawFooter(page, XBrushes.LimeGreen, box, "After page import " + i);
            }

            // Save the document…
            filename = PdfFileUtility.GetTempPdfFullFileName("unittests/IO/ReaderTests/OrientationCustomTestNTStep4");
            doc2.Save(filename);
            static void DrawPageFrame(PdfPage page, XColor color, Int32 width, string? label = null)
            {
                // Draw a frame around the page. Add an optional label.
                using var gfx = XGraphics.FromPdfPage(page);
                var pen = new XPen(XColors.OrangeRed, 10) { LineCap = XLineCap.Round };
                gfx.DrawLine(pen, 0, 0, 200, 200);
                gfx.DrawRectangle(new XPen(color, width), new XRect(0, 0, page.Width.Point, page.Height.Point));
                if (!String.IsNullOrWhiteSpace(label))
                {
                    var font = new XFont("Verdana", 10, XFontStyleEx.Regular);
                    gfx.DrawString(label ?? "", font, XBrushes.Firebrick, 20, 20);
                }
            }

            static void DrawFooter(PdfPage page, XBrush color, XRect box, string footer)
            {
                // Draw a frame around the page. Add an optional label.
                using var gfx = XGraphics.FromPdfPage(page);
                var font = new XFont("Verdana", 10, XFontStyleEx.Regular);
                var format = XStringFormats.BottomCenter;
                gfx.DrawString(footer, font, color, box, format);
            }
        }
    }
}
