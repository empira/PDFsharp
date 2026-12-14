// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

//using PdfSharp.Fonts;
using PdfSharp.Internal;
using PdfSharp.Internal.OpenType;

#if GDI
using System.Runtime.InteropServices;
using GdiFont = System.Drawing.Font;
using GdiFontStyle = System.Drawing.FontStyle;
#endif
#if WPF
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfTypeface = System.Windows.Media.Typeface;
using WpfGlyphTypeface = System.Windows.Media.GlyphTypeface;
#endif

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Drawing
{
    /// <summary>
    /// The raw bytes of a font file in memory.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public sealed class XFontSource
    {
        // Since PDFsharp 7 it based directly on OpenTypeFontSource.
        // Old implementation moved to OpenTypeFontSource.
        // XFontSource is just a thin wrapper of this class.

        // Signature of a true type collection font.
        const uint ttcf = 0x66637474;

        /// <summary>
        /// Initializes a new instance of the <see cref="XFontSource"/> class from a byte array.
        /// </summary>
        XFontSource(byte[] bytes, ulong checksum = 0)
        {
            // Based directly on PdfSharp.OpenType.
            OTFontSource = OpenTypeFontSource.GetOrCreateFrom(bytes, checksum);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFontSource"/> class.
        /// </summary>
        XFontSource(OpenTypeFontSource otFontSource)
        {
            OTFontSource = otFontSource;
        }

        /// <summary>
        /// Gets an existing font source or creates a new one.
        /// A newly created font source is immediately cached.
        /// </summary>
        public static XFontSource GetOrCreateFrom(byte[] bytes)  // #FONTS Make internal by using an IXFontSource
        {
            ulong checksum = ChecksumHelper.CalcChecksum(bytes);
            var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;
            if (fontSourceCache.TryGetFontSource(checksum, out var fontSource))
                return fontSource;

            // Create new instance and cache it
            fontSource = new(bytes, checksum);
            fontSource = fontSourceCache.CacheFontSource(fontSource);
            return fontSource;
        }

        public static XFontSource GetOrCreateFrom(OpenTypeFontSource otFontSource)
        {
            var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;
            if (fontSourceCache.TryGetFontSource(otFontSource.Checksum, out var fontSource))
                return fontSource;

            fontSource = new(otFontSource);
            fontSource = fontSourceCache.CacheFontSource(fontSource);
            return fontSource;
        }

        /// <summary>
        /// Creates an XFontSource from a font file.
        /// </summary>
        /// <param name="path">The path of the font file.</param>
        public static XFontSource CreateFromFile(string path)
        {
            if (String.IsNullOrEmpty(path))
                throw new ArgumentNullException(nameof(path));

            var bytes = File.ReadAllBytes(path);
            return GetOrCreateFrom(bytes);
        }

        /// <summary>
        /// Creates an XFontSource from a uri to a font file.
        /// </summary>
        public static XFontSource CreateFromFile(Uri fontSourceUri)
        {
            if (!fontSourceUri.IsFile)
                throw new ArgumentException(GfxMsgs.Font_NoFileUri(fontSourceUri).Message);

            return CreateFromFile(fontSourceUri.LocalPath);
        }

#if GDI
        internal static XFontSource? GetOrCreateFromGdi(string typefaceKey, GdiFont gdiFont)
        {
            byte[] bytes = ReadFontBytesFromGdi(gdiFont);
            XFontSource fontSource = GetOrCreateFrom(typefaceKey, bytes);
            return fontSource;
        }

        static byte[] ReadFontBytesFromGdi(GdiFont gdiFont)
        {
            ////// Weird: LastError is always 123 or 127. Comment out Debug.Assert.
            ////// StL/23-01-31 Reactivate assertions because I believe the bugs are already fixed in .NET 6.

            ////// First call may get an error from previous calls.
            ////int error = Marshal.GetLastWin32Error();
            //////Debug.Assert(error == 0); May fail with 38
            ////// Second call should return 0-
            ////error = Marshal.GetLastWin32Error();
            ////Debug.Assert(error == 0);

            IntPtr hfont = gdiFont.ToHfont();
            IntPtr hdc = NativeMethods.GetDC(IntPtr.Zero);

            int error = Marshal.GetLastWin32Error();
            //Debug.Assert(error == 0);

            IntPtr oldFont = NativeMethods.SelectObject(hdc, hfont);
            error = Marshal.GetLastWin32Error();
            //Debug.Assert(error == 0);

            // Get size of the font file.
            bool isTtcf = false;
            // In Azure I get 0xc0000022
            int size = NativeMethods.GetFontData(hdc, 0, 0, null, 0);

            // Check for ntstatus.h: #define STATUS_ACCESS_DENIED             ((NTSTATUS)0xC0000022L)
            if ((uint)size == 0xc0000022)
                throw new InvalidOperationException("Microsoft Azure returns STATUS_ACCESS_DENIED ((NTSTATUS)0xC0000022L) from GetFontData. This is a bug in Azure. You must implement a FontResolver to circumvent this issue.");

            if (size == NativeMethods.GDI_ERROR)
            {
                // Assume that the font file is a true type collection.
                size = NativeMethods.GetFontData(hdc, ttcf, 0, null, 0);
                isTtcf = true;
            }
            error = Marshal.GetLastWin32Error();
#if NET8_0_OR_GREATER
            Debug.Assert(error == 0);
#else
            // We ignore error 127 here.
            // We ignore error 2 here if font data was found.
            //Debug.Assert(error == 0 || error == 127 || error == 2 && size > 10000 && isTtcf == false,
            //    "ReadFontBytesFromGdi failed: " + gdiFont.Name + ": " + error + ", size: " + size + ", isTtcf: " + isTtcf);
            if (!(error == 0 || error == 127 || error == 2 && size > 10_000 && isTtcf == false))
            {
                var message = Invariant($"Error while reading GDI FontData: error: {error}, bytes read: {size}");
            }
#endif
            if (size == 0)
                throw new InvalidOperationException("Cannot retrieve font data.");

            byte[] bytes = new byte[size];
            int effectiveSize = NativeMethods.GetFontData(hdc, isTtcf ? ttcf : 0, 0, bytes, size);
            Debug.Assert(size == effectiveSize);
            // Clean up.
            NativeMethods.SelectObject(hdc, oldFont);
            NativeMethods.ReleaseDC(IntPtr.Zero, hdc);

            return bytes;
        }
#endif

#if WPF
        internal static XFontSource GetOrCreateFromWpf(string typefaceKey, WpfGlyphTypeface wpfGlyphTypeface)
        {
            byte[] bytes = ReadFontBytesFromWpf(wpfGlyphTypeface);
            var fontSource = GetOrCreateFrom(typefaceKey, bytes);
            return fontSource;
        }

        internal static byte[] ReadFontBytesFromWpf(WpfGlyphTypeface wpfGlyphTypeface)
        {
            using Stream? fontStream = wpfGlyphTypeface.GetFontStream();
            if (fontStream == null)
                throw new InvalidOperationException("Cannot retrieve font data from WPF glyph typeface.");

            int size = (int)fontStream.Length;
            byte[] bytes = new byte[size];
            var readBytes = fontStream.Read(bytes, 0, size);
            Debug.Assert(readBytes == size);
            return bytes;
        }
#endif

        static XFontSource GetOrCreateFrom(string typefaceKey, byte[] fontBytes)
        {
            ulong checksumKey = ChecksumHelper.CalcChecksum(fontBytes);
            var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;
            if (fontSourceCache.TryGetFontSource(checksumKey, out var fontSource))
            {
                // The font source already exists, but is not yet cached under the specified typeface key.
                //FontFactory.CacheExistingFontSourceWithNewTypefaceKey(typefaceKey, fontSource);
                fontSourceCache.TryAddFontSource(typefaceKey, fontSource);
            }
            else
            {
                // No font source exists. Create new one and cache it.
                fontSource = new(fontBytes, checksumKey);
                fontSourceCache.TryAddFontSource(fontSource);
                fontSourceCache.TryAddFontSource(typefaceKey, fontSource);
            }
            return fontSource;
        }

        /// <summary>
        /// Gets or sets the font face.
        /// </summary>
        internal OpenTypeFont OTFont => OTFontSource.OTFont;

        /// <summary>
        /// Gets the checksum key that uniquely identifies this font source.
        /// </summary>
        internal ulong Checksum => OTFontSource.Checksum;

        /// <summary>
        /// Gets the typeface key from the underlying OpenType font source.
        /// </summary>
        internal string Key => OTFontSource.OTFont.FontDescriptor.Key ?? null!;

        /// <summary>
        /// Gets the bytes of the font.
        /// </summary>
        public byte[] Bytes => OTFontSource.Bytes;

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        public override int GetHashCode() => OTFontSource.GetHashCode();
        
        /// <summary>
        /// Determines whether the specified object is equal to the current object.
        /// </summary>
        /// <param name="obj">The object to compare with the current object.</param>
        /// <returns>
        ///   <see langword="true" /> if the specified object  is equal to the current object; otherwise, <see langword="false" />.
        /// </returns>
        public override bool Equals(object? obj)
        {
            if (obj is not XFontSource fontSource)
                return false;
            return Checksum == fontSource.Checksum;
        }

        internal OpenTypeFontSource OTFontSource { get; init; }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        // ReSharper disable UnusedMember.Local
        internal string DebuggerDisplay =>
            //String.Format(CultureInfo.InvariantCulture, "XFontSource: '{0}', keyhash={1}", Key, Checksum % 99991 /* largest prime number less than 100000 */);
            Invariant($"XFontSource: '{Key}', keyhash={Checksum % 99991:00000}");
    }
}
