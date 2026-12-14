// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

// v7.0 TODO review

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// The raw bytes of a font file in memory.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeFontSource
    {
        // Signature of a true type collection font.
        const uint ttcf = 0x66637474;

        OpenTypeFontSource(byte[] bytes, ulong checksum = 0, bool fontSubset = false)
        {
#if DEBUG
            InstanceNumber = ++_instanceCounter;
#endif
            Bytes = bytes;
            Checksum = checksum;  // Is calculated on demand if 0.

            if (!fontSubset)
            {
                // Create font and font descriptor.
                OTFont = OpenTypeFont.GetOrCreateFrom(this, true);
            }
            else
            {
                // A font subset has no name table etc.
                // Just do not read in the font. 
                // OTFont = new OpenTypeFont(this);
            }
        }

        public static bool TryGetFontSource(string key, [MaybeNullWhen(false)] out OpenTypeFontSource fontSource)
        {
            var otFontSourceCache = OtGlobals.Global.OTFonts.OTFontSourceCache;
            var checksum = UInt64.Parse(key);
            bool success = otFontSourceCache.TryGetFontSource(checksum, out fontSource);
            return success;
        }

        /*public*/ // TODO
        static OpenTypeFontSource CreateNonCachedFontSource(byte[] bytes)
        {
            // Create a font source plus fonts plus font descriptors just for testing a file.
            // May be useful for probing a folder with font files.
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets an existing font source or creates a new one.
        /// A new font source is cached in OpenTypeFontSourceCache.
        /// </summary>
        public static OpenTypeFontSource GetOrCreateFrom(byte[] bytes, ulong checksum = 0)
        {
            // Check if we already have a key.
            checksum = checksum == 0 ? ChecksumHelper.CalcChecksum(bytes) : checksum;

            var otFontSourceCache = OtGlobals.Global.OTFonts.OTFontSourceCache;
            if (otFontSourceCache.TryGetFontSource(checksum, out var fontSource))
                return fontSource;

            fontSource = new(bytes, checksum);
            fontSource = otFontSourceCache.CacheFontSource(fontSource);
            return fontSource;
        }

        /// <summary>
        /// Creates an OpenTypeFontSource from a URI.
        /// Returns null if the URI does not exist or is not a file URI.
        /// </summary>
        public static OpenTypeFontSource? GetOrCreateFrom(Uri fontUri)
        {
            if (fontUri.IsFile)
            {
                var path = fontUri.LocalPath;
                if (String.IsNullOrEmpty(path))
                    throw new ArgumentNullException(nameof(path), "URI does not contain a local path.");

                var bytes = File.ReadAllBytes(path);
                return GetOrCreateFrom(bytes);
            }
            return null;
        }

#if not_used  // DELETE
        static OpenTypeFontSource GetOrCreateFromBytes(string typefaceKey, byte[] fontBytes)
        {
            Debug.Assert(typefaceKey.Contains('|'));
            ulong checksumKey = ChecksumHelper.CalcChecksum(fontBytes);
            if (OpenTypeFontFactory.TryGetFontSourceByKey(checksumKey, out var fontSource))
            {
                // The font source already exists, but is not yet cached under the specified typeface key.
                OpenTypeFontFactory.CacheExistingFontSourceWithNewTypefaceKey(typefaceKey, fontSource);
            }
            else
            {
                // No font source exists. Create new one and cache it.
                fontSource = new(fontBytes, checksumKey);
                OpenTypeFontFactory.CacheNewFontSource(typefaceKey, fontSource);
            }
            return fontSource;
        }
#endif

        /// <summary>
        /// Creates a font source from a byte array.
        /// The result is not cached.
        /// </summary>
        public static OpenTypeFontSource CreateCompiledFont(byte[] bytes)
        {
            var fontSource = new OpenTypeFontSource(bytes, 0, true);
            return fontSource;
        }

        /// <summary>
        /// Gets or sets the first font.
        /// </summary>
        public OpenTypeFont OTFont { get; set; } = null!;

        public bool IsTrueTypeCollection => NumberOfFontFaces > 1;

        public int NumberOfFontFaces => 1;  // OpenType collections is not yet implemented

        public OpenTypeFont GetOTFontFace(int faceIndex)
        {
#if NET8_0_OR_GREATER // TODO EXTENSIONS    
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(faceIndex, NumberOfFontFaces, nameof(faceIndex));
#endif

            if (faceIndex == 1)
                return OTFont;

            throw new NotSupportedException("TODO other fonts");
        }

        /// <summary>
        /// Gets the checksum that uniquely identifies this font source.
        /// </summary>
        public ulong Checksum
        {
            get
            {
                if (field == 0)
                    field = ChecksumHelper.CalcChecksum(Bytes);
                return field;
            }
        }

        /// <summary>
        /// Gets the bytes of the font.
        /// </summary>
        public byte[] Bytes { get; }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        public override int GetHashCode()
            => (int)((Checksum >> 32) ^ Checksum);

        /// <summary>
        /// Determines whether the specified object is equal to the current object.
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj is not OpenTypeFontSource fontSource)
                return false;
            return Checksum == fontSource.Checksum;
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        // ReSharper disable UnusedMember.Local
        internal string DebuggerDisplay
#if DEBUG
            => Invariant($"OpenTypeFontSource: id={InstanceNumber:00}");
#else
            => Invariant($"OpenTypeFontSource: id={-1:00}");
#endif
#if DEBUG
        /// <summary>
        /// The unique instance number used for debugging font management.
        /// </summary>
        internal readonly int InstanceNumber;

        static int _instanceCounter;
#endif
    }
}
