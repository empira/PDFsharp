// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member
#pragma warning disable IDE0290

namespace PdfSharp.Internal.OpenType
{
    // TODO: Should be part of a Font, not only FontFamily, for convenience
    public struct OpenTypeFontFamilyMetrics //: IEquatable<CanvasGlyphMetrics>
    {
        public OpenTypeFontFamilyMetrics(int baseline, int lineSpacing)
        {
            Baseline = baseline;
            LineSpacing = lineSpacing;
        }

        public int Baseline;
        public int LineSpacing;

        //public static bool operator ==(OpenTypeGlyphMetrics x, OpenTypeGlyphMetrics y);
        //public static bool operator !=(OpenTypeGlyphMetrics x, OpenTypeGlyphMetrics y);
        //public bool Equals(OpenTypeGlyphMetrics other);
        //public override bool Equals(object obj);
        //public override int GetHashCode();
    }
}
