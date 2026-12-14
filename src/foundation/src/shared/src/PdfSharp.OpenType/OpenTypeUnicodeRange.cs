// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Represents a range, from starting to ending code points, of Unicode characters.
    /// The values must be in range U+0000 to U+10FFFF, but this is not checked in the code.
    /// </summary>
    public struct OpenTypeUnicodeRange
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeRect"/> struct.
        /// </summary>
        public OpenTypeUnicodeRange()
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeRect"/> struct.
        /// </summary>
        public OpenTypeUnicodeRange(int first, int last)
        {
            First = first;
            Last = last;
        }

        /// <summary>
        /// The first code point in the Unicode range.
        /// </summary>
        public int First;

        /// <summary>
        /// The last code point in the Unicode range.
        /// </summary>
        public int Last;
    }
}
