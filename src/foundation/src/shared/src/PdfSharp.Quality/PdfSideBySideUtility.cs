// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Text;

namespace PdfSharp.Quality
{
    public class PdfSideBySideUtility : Snippet
    {
        public void PdfsSideBySide(string outputFile, string leftPdf, string rightPdf, bool addGrid)
        {
            var docResults = new PdfDocument();

            // Case portrait: A 21 cm page will be drawn on one half of a landscape A4 page.
            var a4 = XUnit.FromCentimeter(21); // Width for (shrunk) A4 page.
            var gridSize = a4 - XUnit.FromCentimeter(1); // Give grid a 5 mm border.
            var gridPoints = (int)(gridSize.Point / 16) * 16;
            var a4Height = XUnit.FromCentimeter(29.7);
            var gridSizeHeight = a4Height - XUnit.FromCentimeter(1); // Give grid a 5 mm border.
            var gridPointsHeight = (int)(gridSizeHeight.Point / 16) * 16;
            var gridX = Math.Round((a4.Point - gridPoints) / 2);
            var gridY = Math.Round((a4Height.Point - gridPointsHeight) / 2);

            var drawGrid = true;

            var docDdl = XPdfForm.FromFile(leftPdf);
            var docReference = XPdfForm.FromFile(rightPdf);

            for (int idx = 0; idx < docReference.PageCount || idx < docDdl.PageCount; ++idx)
            {
                // Determine orientation.
                bool isPortrait = false;
                if (idx < docDdl.PageCount)
                {
                    docDdl.PageIndex = idx;
                    isPortrait = docDdl.Page!.Orientation == PageOrientation.Portrait;
                }
                if (idx < docReference.PageCount)
                {
                    docReference.PageIndex = idx;
                    isPortrait = docDdl.Page!.Orientation == PageOrientation.Portrait;
                }

                var page = docResults.AddPage();
                if (isPortrait)
                {
                    page.Size = PageSize.A3;
                    // Make page Landscape if reference page is portrait and vice versa.
                    page.Orientation = PageOrientation.Landscape;
                }
                else
                {
                    page.Size = PageSize.A4;
                    // Make page Landscape if reference page is portrait and vice versa.
                    page.Orientation = PageOrientation.Landscape;
                    page.Width = XUnit.FromCentimeter(29.7 * 2);
                }

                var width = page.MediaBox.Width;
                var height = page.MediaBox.Height;

                using (var gfx = XGraphics.FromPdfPage(page))
                {
                    // Note: DrawTiledBox is buggy, but must not be changed (fixed).
                    // As a workaround, we only invoke it with int parameters.
                    // Draw DDL result on the left half.
                    if (idx < docDdl.PageCount)
                    {
                        if (drawGrid)
                        {
                            if (isPortrait)
                                DrawTiledBox(gfx, gridX, gridY, gridPoints, gridPointsHeight, 8);
                            else
                                DrawTiledBox(gfx, gridX, gridY, gridPointsHeight, gridPoints, 8);
                        }

                        docDdl.PageIndex = idx;
                        gfx.DrawImage(docDdl, 0, 0, width / 2, height);
                    }

                    // Draw Reference page on the right half.
                    if (idx < docReference.PageCount)
                    {
                        if (drawGrid)
                        {
                            if (isPortrait)
                                DrawTiledBox(gfx, gridX + width / 2, gridY, gridPoints, gridPointsHeight, 8);
                            else
                                DrawTiledBox(gfx, gridX + width / 2, gridY, gridPointsHeight, gridPoints, 8);
                        }

                        docReference.PageIndex = idx;
                        gfx.DrawImage(docReference, width / 2, 0, width / 2, height);
                    }
                }
            }

            docResults.Save(outputFile);
        }

        public override void RenderSnippet(XGraphics gfx)
        {
            // Must not be invoked.
            throw new NotImplementedException();
        }
    }
}
