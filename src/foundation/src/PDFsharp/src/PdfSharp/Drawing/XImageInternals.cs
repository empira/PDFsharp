// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Internal;
using PdfSharp.Internal.Threading;
using PdfSharp.Internal.Imaging;
using PdfSharp.Logging;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Advanced;
#if CORE
// Nothing to import.
#endif
#if GDI
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
#endif
#if WPF
using System.Text;
using System.Windows.Media.Imaging;
#endif

namespace PdfSharp.Drawing.Internals
{
    /// <summary>
    /// Grants access to internal members of the XImage class.
    /// </summary>
    public class XImageInternals
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="XImage"/> class.
        /// </summary>
        internal XImageInternals(XImage image)
        {
            _image = image;
        }

        /// <summary>
        /// Gets the underlying imported image.
        /// </summary>
        public ImportedImage? ImportedImage => _image._importedImage;

        private readonly XImage _image;
    }
}
