// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#if !PSG

using PdfSharp.Drawing;

/// <summary>
/// Some no-operation extension for the case that the code is not complied with PDFsharp Graphics.
/// </summary>
public static class NonPsgIdentityExtensions
{
    extension(XPoint point)
    {
        /// <summary>
        /// A no-operation extension for the case that the code is not complied with PDFsharp Graphics.
        /// </summary>
        public PdfSharp.Drawing.XPoint AsXPoint => point;
    }

    extension(XPoint[] points)
    {
        /// <summary>
        /// A no-operation extension for the case that the code is not complied with PDFsharp Graphics.
        /// </summary>
        public PdfSharp.Drawing.XPoint[] AsXPoints => points;
    }

    extension(XRect rect)
    {
        /// <summary>
        /// A no-operation extension for the case that the code is not complied with PDFsharp Graphics.
        /// </summary>
        public PdfSharp.Drawing.XRect AsXRect => rect;
    }
}
#endif