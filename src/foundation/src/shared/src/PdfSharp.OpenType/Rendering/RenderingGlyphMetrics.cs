// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Internal.OpenType.Rendering;

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

#pragma warning disable IDE0290

namespace PdfSharp.Internal.OpenType.Rendering
{
    public struct RenderingGlyphMetrics //: IEquatable<RenderingGlyphMetrics>
    {
        public RenderingGlyphMetrics(
            float leftSideBearing, float advanceWidth, float rightSideBearing,
            float topSideBearing, float advanceHeight, float bottomSideBearing,
            float verticalOrigin, float distancesFromHorizontalBaselineToBlackBoxBottom,
            RenderingRect drawBounds)
        {
            LeftSideBearing = leftSideBearing;
            AdvanceWidth = advanceWidth;
            RightSideBearing = rightSideBearing;
            TopSideBearing = topSideBearing;
            AdvanceHeight = advanceHeight;
            BottomSideBearing = bottomSideBearing;
            VerticalOrigin = verticalOrigin;
            DistancesFromHorizontalBaselineToBlackBoxBottom = distancesFromHorizontalBaselineToBlackBoxBottom;
            DrawBounds = drawBounds;
        }

        public float LeftSideBearing;
        public float AdvanceWidth;
        public float RightSideBearing;
        public float TopSideBearing;
        public float AdvanceHeight;
        public float BottomSideBearing;
        public float VerticalOrigin;
        public float DistancesFromHorizontalBaselineToBlackBoxBottom;
        public RenderingRect DrawBounds;

        //public static bool operator ==(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
        //public static bool operator !=(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
        //public bool Equals(CanvasGlyphMetrics other);
        //public override bool Equals(object obj);
        //public override int GetHashCode();
    }
}
