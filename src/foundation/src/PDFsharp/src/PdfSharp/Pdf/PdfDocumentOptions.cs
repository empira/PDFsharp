// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

// ReSharper disable ConvertToAutoProperty

using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;

namespace PdfSharp.Pdf
{
    /// <summary>
    /// Holds information how to handle the document when it is saved as PDF stream.
    /// </summary>
    public sealed class PdfDocumentOptions
    {
        // Acrobat crashes if a PDF file contains an empty stream that is compressed and 
        // therefore about 2 to 4 bytes long. So we do not compress very short streams
        // at all.
        internal const int StreamLengthCompressionThreshold = 32;

        internal PdfDocumentOptions(PdfDocument document)
        {
            //_deflateContents = true;
            //_writeProcedureSets = true;
        }

        /// <summary>
        /// Gets or sets the color mode.
        /// </summary>
        public PdfColorMode ColorMode
        {
            get => _colorMode;
            set => _colorMode = value;
        }
        PdfColorMode _colorMode = PdfColorMode.Rgb;

        /// <summary>
        /// Gets or sets a value indicating whether to compress content streams of PDF pages.
        /// </summary>
        public bool CompressContentStreams
        {
            get => _compressContentStreams;
            set => _compressContentStreams = value;
        }
#if DEBUG
        bool _compressContentStreams = false;
#else
        bool _compressContentStreams = true;
#endif

        /// <summary>
        /// Gets or sets a value indicating that all objects are not compressed.
        /// </summary>
        public bool NoCompression
        {
            get => _noCompression;
            set => _noCompression = value;
        }
        bool _noCompression;

        /// <summary>
        /// Gets or sets the flate encode mode. Besides the balanced default mode you can set modes for best compression (slower) or best speed (larger files).
        /// </summary>
        public PdfFlateEncodeMode FlateEncodeMode
        {
            get => _flateEncodeMode;
            set => _flateEncodeMode = value;
        }
        PdfFlateEncodeMode _flateEncodeMode = PdfFlateEncodeMode.Default;

        /// <summary>
        /// Gets or sets a value indicating whether to compress bilevel images using CCITT compression.
        /// With true, PDFsharp will try FlateDecode CCITT and will use the smallest one or a combination of both.
        /// With false, PDFsharp will always use FlateDecode only - files may be a few bytes larger, but file creation is faster.
        /// </summary>
        public bool EnableCcittCompressionForBilevelImages
        {
            get => _enableCcittCompressionForBilevelImages;
            set => _enableCcittCompressionForBilevelImages = value;
        }
        bool _enableCcittCompressionForBilevelImages = false;

        /// <summary>
        /// Gets or sets a value indicating whether an image mask will be created
        /// for images with an alpha mask.
        /// As of PDF 1.3, images can have a Mask that is either opaque or transparent.
        /// As of PDF 1.4, images can have an SMask which is an alpha mask.
        /// PDF viewer should ignore Mask if SMask is also present.
        /// PDFsharp up to 6.5.0 always created Mask and SMask.
        /// Set this value to true to get the old behavior.
        /// </summary>
        public bool CreateImageMaskFromAlphaMask
        {
            get => _createImageMaskFromAlphaMask;
            set => _createImageMaskFromAlphaMask = value;
        }
        bool _createImageMaskFromAlphaMask = false;

        /// <summary>
        /// Gets or sets a value indicating whether to compress JPEG images with the FlateDecode filter.
        /// </summary>
        public PdfUseFlateDecoderForJpegImages UseFlateDecoderForJpegImages
        {
            get => _useFlateDecoderForJpegImages;
            set => _useFlateDecoderForJpegImages = value;
        }
        PdfUseFlateDecoderForJpegImages _useFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Never;

        /// <summary>
        /// Gets or sets a value used for the PdfWriterLayout in PdfWriter.
        /// </summary>
        public PdfWriterLayout Layout
        {
            get => _writerLayout;
            set => _writerLayout = value;
        }

        /// <summary>
        /// Checks whether a content stream can be compressed.
        /// Returns true if content stream compression is enabled and the stream is large enough for compression.
        /// </summary>
        internal bool CompressibleContentStream(PdfDictionary.PdfStream stream)
        {
            return CompressContentStreams &&
                   stream.Value.Length > StreamLengthCompressionThreshold;
        }

        /// <summary>
        /// Checks whether a content stream can be compressed.
        /// Returns true if content stream compression is enabled and the stream is large enough for compression.
        /// </summary>
        internal bool CompressibleContentStream(PdfFormXObject? form)
        {
            return CompressContentStreams &&
                   form?.Stream?.Value.Length > StreamLengthCompressionThreshold;
        }

        /// <summary>
        /// Checks if a stream is large enough for compression.
        /// This static method does not check any document options.
        /// Compressing very small streams will result in larger PDF files.
        /// </summary>
        internal static bool CompressibleStream(int streamLength)
        {
            return streamLength > StreamLengthCompressionThreshold;
        }

        PdfWriterLayout _writerLayout =
#if DEBUG
            PdfWriterLayout.Verbose;
#else
            PdfWriterLayout.Compact;
#endif
    }
}
