// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Internal.Imaging;
using PdfSharp.Logging;
using System.IO;

namespace PdfSharp.Internal.Imaging
{
    /// <summary>
    /// Image importer class.
    /// </summary>
    public static class ImageImporter
    {
        /// <summary>
        /// Tries to import an image. Returns true on success.
        /// </summary>
        /// <param name="bitmapImageStream">The bitmap image stream.</param>
        /// <param name="importedImage">The imported image.</param>
        public static bool TryImportImage(Stream bitmapImageStream,
            [MaybeNullWhen(false)] out ImportedImage importedImage)
        {
            try
            {
                byte[] bitmapBytes;
                using (var worker = new StreamReaderWorker(bitmapImageStream))
                {
                    bitmapBytes = worker.Data;
                    Debug.Assert(bitmapBytes.Length == worker.Length);
                }
                return TryImportImage(bitmapBytes, out importedImage);
            }
            catch (Exception ex)
            {
                LogHost.Logger.LogWarning(
                    $"Unhandled exception in TryImportImage, maybe caused by an unsupported image format. {ex.ToString()}");
            }

            importedImage = null!;
            return false;
        }

        /// <summary>
        /// Tries to import an image. Returns true on success.
        /// </summary>
        /// <param name="bitmapBytes">The bitmap bytes.</param>
        /// <param name="importedImage">The imported image.</param>
        public static bool TryImportImage(byte[] bitmapBytes,
            [MaybeNullWhen(false)] out ImportedImage importedImage)
        {
#if true
            foreach (var importer in Importers)
            {
                if (importer.TryImport(bitmapBytes, out importedImage))
                    return true;
            }
#else
            if (PngImporter.TryImport(bitmapBytes, out importedImage))
                return true;

            if (JpegImporter.TryImport(bitmapBytes, out importedImage))
                return true;

            if (BmpImporter.TryImport(bitmapBytes, out importedImage))
                return true;
#endif
            importedImage = null!;
            return false;
        }

        /// <summary>
        /// Tries to import a BMP image. Returns true on success.
        /// </summary>
        /// <param name="bitmapBytes">The bitmap bytes.</param>
        /// <param name="importedImage">The imported image.</param>
        public static bool TryImportImageBmp(byte[] bitmapBytes,
            [MaybeNullWhen(false)] out ImportedImage importedImage)
        {
            if (BmpImporter.TryImport(bitmapBytes, out importedImage))
                return true;
            importedImage = null!;
            return false;
        }

        static readonly BmpImageImporter BmpImporter = new();
        static readonly JpegImageImporter JpegImporter = new();
        static readonly PngImageImporter PngImporter = new();
        static readonly BitmapImageImporter[] Importers = [JpegImporter, PngImporter, BmpImporter];
    }
}
