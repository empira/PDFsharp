// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable IDE0044

namespace PdfSharp.Internal.OpenType.Rendering
{
    /// <summary>
    /// A low level rectangle structure with float values.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public struct RenderingRect //: IFormattable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RenderingRect"/> struct.
        /// </summary>
        public RenderingRect()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="RenderingRect"/> struct.
        /// </summary>
        public RenderingRect(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        //public Rect(Point point1, Point point2);
        //public Rect(Point location, Size size);

        /// <summary>
        /// The x value.
        /// </summary>
        public float X;

        /// <summary>
        /// The y value.
        /// </summary>
        public float Y;

        /// <summary>
        /// The Width value.
        /// </summary>
        public float Width;

        /// <summary>
        /// The Height value.
        /// </summary>
        public float Height;

        /// <summary>
        /// Gets the left side of the rectangle.
        /// </summary>
        public float Left => X;

        /// <summary>
        /// Gets the top side of the rectangle.
        /// </summary>
        public float Top => Y;

        /// <summary>
        /// Gets the right side of the rectangle.
        /// </summary>
        public float Right => X + Width;

        /// <summary>
        /// Gets the bottom side of the rectangle.
        /// </summary>
        public float Bottom => Y + Height;

        // REVIEW
        //public static Rect Empty { get; }
        //public bool IsEmpty { get; }
        //public bool Contains(Point point);
        //public void Intersect(Rect rect);
        //public void Union(Rect rect);
        //public void Union(Point point);
        //public override string ToString();
        //public string ToString(IFormatProvider provider);
        //string IFormattable.ToString(string format, IFormatProvider provider);
        //public bool Equals(Rect value);
        //public static bool operator ==(Rect rect1, Rect rect2);
        //public static bool operator !=(Rect rect1, Rect rect2);
        //public override bool Equals(object o);
        //public override int GetHashCode();

        string DebuggerDisplay => Invariant($"RenderingRect=({X} {Y} {Width} {Height})");
    }
}
