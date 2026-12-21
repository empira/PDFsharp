// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.TestHelper;
using Xunit;
using FluentAssertions;

namespace PdfSharp.Tests.Drawing
{
    [Collection("PDFsharp")]
    public class StartFigureTests
    {
        [Fact]
        public void StartFigure_before_each_AddLine_creates_separate_lines()
        {
            // Repro from issue #396.
            var path = new XGraphicsPath();
            for (int idx = 0; idx < 4; idx++)
            {
                path.StartFigure();
                path.AddLine(50, 50 + idx * 20, 250, 50 + idx * 20);
            }

            GetPathOperators(path).Should().Equal("m", "l", "m", "l", "m", "l", "m", "l", "S");
        }

        [Fact]
        public void AddLine_without_StartFigure_still_connects_lines()
        {
            var path = new XGraphicsPath();
            path.AddLine(50, 50, 250, 50);
            path.AddLine(50, 70, 250, 70);
            path.AddLine(50, 90, 250, 90);

            GetPathOperators(path).Should().Equal("m", "l", "l", "l", "l", "l", "S");
        }

        [Fact]
        public void StartFigure_before_AddBezier_starts_new_figure()
        {
            var path = new XGraphicsPath();
            path.AddLine(50, 50, 250, 50);
            path.StartFigure();
            path.AddBezier(50, 100, 100, 150, 200, 150, 250, 100);

            GetPathOperators(path).Should().Equal("m", "l", "m", "c", "S");
        }

        [Fact]
        public void StartFigure_before_AddArc_starts_new_figure()
        {
            var path = new XGraphicsPath();
            path.AddLine(50, 50, 250, 50);
            path.StartFigure();
            path.AddArc(50, 100, 200, 100, 0, 90);

            GetPathOperators(path).Should().Equal("m", "l", "m", "c", "S");
        }

        [Fact]
        public void StartFigure_before_AddCurve_starts_new_figure()
        {
            var path = new XGraphicsPath();
            path.AddLine(50, 50, 250, 50);
            path.StartFigure();
            path.AddCurve([new XPoint(50, 100), new XPoint(250, 150)]);

            GetPathOperators(path).Should().Equal("m", "l", "m", "c", "S");
        }

        [Fact]
        public void StartFigure_on_empty_path_and_repeated_StartFigure_add_no_operators()
        {
            var path = new XGraphicsPath();
            path.StartFigure();
            path.StartFigure();
            path.AddLine(50, 50, 250, 50);
            path.StartFigure();
            path.StartFigure();
            path.StartFigure();
            path.AddLine(50, 70, 250, 70);

            GetPathOperators(path).Should().Equal("m", "l", "m", "l", "S");
        }

        [Fact]
        public void Cloned_path_after_StartFigure_starts_new_figure_with_next_segment()
        {
            var path = new XGraphicsPath();
            path.AddLine(50, 50, 250, 50);
            path.StartFigure();

            var clone = (XGraphicsPath)path.Clone();
            clone.AddLine(50, 70, 250, 70);

            GetPathOperators(clone).Should().Equal("m", "l", "m", "l", "S");
        }

        [Fact]
        public void Filled_path_with_StartFigure_contains_separate_figures()
        {
            var path = new XGraphicsPath();
            path.AddLines([new XPoint(50, 50), new XPoint(150, 50), new XPoint(100, 100)]);
            path.StartFigure();
            path.AddLines([new XPoint(200, 50), new XPoint(300, 50), new XPoint(250, 100)]);

            GetPathOperators(path, XBrushes.Black).Should().Equal("m", "l", "l", "m", "l", "l", "f*");
        }

        static string[] GetPathOperators(XGraphicsPath path, XBrush? brush = null)
        {
            var document = new PdfDocument();
            document.Options.CompressContentStreams = false;
            var page = document.AddPage();
            using (var gfx = XGraphics.FromPdfPage(page))
            {
                if (brush is null)
                    gfx.DrawPath(XPens.Black, path);
                else
                    gfx.DrawPath(brush, path);
            }

            var content = PdfFileHelper.GetPageContentStream(document, 0);
            return content
                .Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
                .Where(token => token is "m" or "l" or "c" or "h" or "S" or "s" or "f" or "f*" or "B" or "B*")
                .ToArray();
        }
    }
}
