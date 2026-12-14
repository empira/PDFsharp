// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

//using PdfSharp.Drawing;
//using PdfSharp.Fonts;
//using PdfSharp.Internal;
//using PdfSharp.Pdf.Internal;
//using System.Drawing;

#pragma warning disable IDE0290

namespace PdfSharp.Internal.OpenType.Rendering
{
    public struct RenderingFontFaceMetrics //: IEquatable<CanvasGlyphMetrics>
    {
        public RenderingFontFaceMetrics(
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

        //public static bool operator ==(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
        //public static bool operator !=(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
        //public bool Equals(CanvasGlyphMetrics other);
        //public override bool Equals(object obj);
        //public override int GetHashCode();
    }
    
    //public struct RenderingGlyphMetrics //: IEquatable<CanvasGlyphMetrics>
    //{
    //    public RenderingGlyphMetrics(
    //        float leftSideBearing, float advanceWidth, float rightSideBearing,
    //        float topSideBearing, float advanceHeight, float bottomSideBearing,
    //        float verticalOrigin, float distancesFromHorizontalBaselineToBlackBoxBottom,
    //        RenderingRect drawBounds)
    //    {
    //        LeftSideBearing = leftSideBearing;
    //        AdvanceWidth = advanceWidth;
    //        RightSideBearing = rightSideBearing;
    //        TopSideBearing = topSideBearing;
    //        AdvanceHeight = advanceHeight;
    //        BottomSideBearing = bottomSideBearing;
    //        VerticalOrigin = verticalOrigin;
    //        DistancesFromHorizontalBaselineToBlackBoxBottom = distancesFromHorizontalBaselineToBlackBoxBottom;
    //        DrawBounds = drawBounds;
    //    }

    //    public float LeftSideBearing;
    //    public float AdvanceWidth;
    //    public float RightSideBearing;
    //    public float TopSideBearing;
    //    public float AdvanceHeight;
    //    public float BottomSideBearing;
    //    public float VerticalOrigin;
    //    public float DistancesFromHorizontalBaselineToBlackBoxBottom;
    //    public RenderingRect DrawBounds;

    //    //public static bool operator ==(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
    //    //public static bool operator !=(CanvasGlyphMetrics x, CanvasGlyphMetrics y);
    //    //public bool Equals(CanvasGlyphMetrics other);
    //    //public override bool Equals(object obj);
    //    //public override int GetHashCode();
    //}
}
