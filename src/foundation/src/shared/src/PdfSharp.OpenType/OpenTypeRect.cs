// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable IDE0044

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// A low level rectangle structure with integer values.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public struct OpenTypeRect //: IFormattable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeRect"/> struct.
        /// </summary>
        public OpenTypeRect()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeRect"/> struct.
        /// </summary>
        public OpenTypeRect(int x, int y, int width, int height)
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
        public int X;

        /// <summary>
        /// The Width value.
        /// </summary>
        public int Y;

        /// <summary>
        /// The y value.
        /// </summary>
        public int Width;

        /// <summary>
        /// The Height value.
        /// </summary>
        public int Height;

        /// <summary>
        /// Gets the left side of the rectangle.
        /// </summary>
        public int Left => X;

        /// <summary>
        /// Gets the top side of the rectangle.
        /// </summary>
        public int Top => Y;

        /// <summary>
        /// Gets the right side of the rectangle.
        /// </summary>
        public int Right => X + Width;

        /// <summary>
        /// Gets the bottom side of the rectangle.
        /// </summary>
        public int Bottom => Y + Height;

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

        string DebuggerDisplay => Invariant($"Rect=({X} {Y} {Width} {Height})");
    }
}
