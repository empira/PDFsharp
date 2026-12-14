// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member
#pragma warning disable IDE0290

namespace PdfSharp.Internal.OpenType
{
    public struct OpenTypeGlyphMetrics //: IEquatable<CanvasGlyphMetrics>
    {
        public OpenTypeGlyphMetrics(
            int leftSideBearing, int advanceWidth, int rightSideBearing,
            int topSideBearing, int advanceHeight, int bottomSideBearing,
            int verticalOrigin, int distancesFromHorizontalBaselineToBlackBoxBottom,
            OpenTypeRect drawBounds)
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

        public int LeftSideBearing;

        public int AdvanceWidth;

        public int RightSideBearing;

        public int TopSideBearing;

        public int AdvanceHeight;

        public int BottomSideBearing;

        public int VerticalOrigin;

        public int DistancesFromHorizontalBaselineToBlackBoxBottom;

        public OpenTypeRect DrawBounds;

        //public static bool operator ==(OpenTypeGlyphMetrics x, OpenTypeGlyphMetrics y);
        //public static bool operator !=(OpenTypeGlyphMetrics x, OpenTypeGlyphMetrics y);
        //public bool Equals(OpenTypeGlyphMetrics other);
        //public override bool Equals(object obj);
        //public override int GetHashCode();
    }
}
