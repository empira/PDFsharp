// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Drawing
{
    /// <summary>
    /// Indicates how to handle the first point of a path.
    /// </summary>
    enum PathStart
    {
        /// <summary>
        /// Set the current position to the first point.
        /// </summary>
        MoveToFirst,

        /// <summary>
        /// Draws a line to the first point.
        /// </summary>
        LineToFirst,

        /// <summary>
        /// Ignores the first point.
        /// </summary>
        IgnoreFirst,
    }
}
