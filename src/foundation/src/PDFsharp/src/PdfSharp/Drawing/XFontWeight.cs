// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Internal.OpenType;

namespace PdfSharp.Drawing
{
    /// <summary>
    /// Defines the density of a typeface, in terms of the lightness or heaviness of the strokes.
    /// </summary>
    [DebuggerDisplay("'{Weight}'")]
    public readonly struct XFontWeight : IFormattable
    {
        internal XFontWeight(int weight)
        {
            _weight = weight - 400;
        }

        /// <summary>
        /// Gets the weight of the font, a value between 1 and 999.
        /// </summary>
        internal int Weight => RealWeight;

        internal static XFontWeight FromOpenTypeWeight(int fontWeight)
        {
            if (fontWeight is < 1 or > 999)
                throw new ArgumentOutOfRangeException(nameof(fontWeight), @"Parameter must be between 1 and 999.");
            return new(fontWeight);
        }

        /// <summary>
        /// Returns a value that represents the OpenType usWeightClass for the OpenTypeFontWeight object.
        /// </summary>
        public OpenTypeFontWeight ToOpenTypeWeight() => (OpenTypeFontWeight)RealWeight;

        /// <summary>
        /// Compares the specified font weights.
        /// </summary>
        public static int Compare(XFontWeight left, XFontWeight right)
            => left._weight - right._weight;

        /// <summary>
        /// Implements the operator &lt;.
        /// </summary>
        public static bool operator <(XFontWeight left, XFontWeight right)
            => Compare(left, right) < 0;

        /// <summary>
        /// Implements the operator &lt;=.
        /// </summary>
        public static bool operator <=(XFontWeight left, XFontWeight right)
            => Compare(left, right) <= 0;

        /// <summary>
        /// Implements the operator &gt;.
        /// </summary>
        public static bool operator >(XFontWeight left, XFontWeight right)
            => Compare(left, right) > 0;

        /// <summary>
        /// Implements the operator &gt;=.
        /// </summary>
        public static bool operator >=(XFontWeight left, XFontWeight right)
            => Compare(left, right) >= 0;

        /// <summary>
        /// Implements the operator ==.
        /// </summary>
        public static bool operator ==(XFontWeight left, XFontWeight right)
            => Compare(left, right) == 0;

        /// <summary>
        /// Implements the operator !=.
        /// </summary>
        public static bool operator !=(XFontWeight left, XFontWeight right)
            => !(left == right);

        /// <summary>
        /// Determines whether the specified <see cref="XFontWeight"/> is equal to the current <see cref="XFontWeight"/>.
        /// </summary>
        public bool Equals(XFontWeight obj)
            => this == obj;

        /// <summary>
        /// Determines whether the specified <see cref="T:System.Object"/> is equal to the current <see cref="T:System.Object"/>.
        /// </summary>
        public override bool Equals(object? obj)
            => obj is XFontWeight weight && this == weight;

        /// <summary>
        /// Serves as a hash function for this type.
        /// </summary>
        public override int GetHashCode() => _weight;

        int RealWeight => _weight + 400;

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        public override string ToString()
            => ConvertToString(null, null);

        string IFormattable.ToString(string? format, IFormatProvider? provider)
            => ConvertToString(format, provider);

        internal string ConvertToString(string? format, IFormatProvider? provider)
        {
            provider ??= CultureInfo.InvariantCulture;
            if (!XFontWeights.FontWeightToString(Weight, out var weight))
                return Weight.ToString(format, provider);
            return weight;
        }

        /// <summary>
        /// Simple hack to make it work...
        /// </summary>
        internal static XFontWeight FromGdiFontStyle(XFontStyleEx style)
        {
            // Mask out Underline, Strikeout, etc.
            return (style & XFontStyleEx.BoldItalic) switch
            {
                XFontStyleEx.Regular => XFontWeights.Normal,
                XFontStyleEx.Bold => XFontWeights.Bold,
                XFontStyleEx.Italic => XFontWeights.Normal,
                XFontStyleEx.BoldItalic => XFontWeights.Bold,
                _ => XFontWeights.Normal
            };
        }

        // OpenTypeWeight - 400.
        readonly int _weight;
    }
}
