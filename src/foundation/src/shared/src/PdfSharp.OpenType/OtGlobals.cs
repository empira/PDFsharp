// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Text;
using Microsoft.Extensions.Logging;
using PdfSharp.Logging;

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// The class that holds all OpenType global stuff in a singleton.
    /// </summary>
    public partial class OtGlobals
    {
        OtGlobals()
        {
            IncrementVersion();
        }

        public static OtGlobals Global => _global;

        public static void RecreateOtGlobals()
        {
            _global = new();
        }

        internal void IncrementVersion() => _version = _globalVersionCount++;

        /// <summary>
        /// Gets the version of this instance.
        /// </summary>
        public int Version => _version;
        int _version;

        public readonly OpenTypeFontStorage OTFonts = new();

        /// <summary>
        /// The global version count gives every new instance of OtGlobals a new unique
        /// version number.
        /// </summary>
        static int _globalVersionCount;

        /// <summary>
        /// The container of all global stuff in PDFsharp.OpenType.
        /// By creating a new instance of OtGlobals all caches are reset
        /// as if an application starts in a new process.
        /// </summary>
        static OtGlobals _global = new();

        public string GetCacheState()
        {
            var otStorage = _global.OTFonts;
            var state = otStorage.OTFontSourceCache.GetFontSourceCacheState();
            state += otStorage.OTFontCache.GetFontCacheState();
            //state += otStorage.OTFontDescriptorCache.GetFontDescriptorCacheState();
            state += otStorage.OTGlyphTypefaceCache.GetGlyphTypefaceCacheState();
            state += otStorage.OTFontFamilyCache.GetFontFamilyCacheState();

            return state;
        }

        /// <summary>
        /// Stores font information from PdfSharp.OpenType assembly.
        /// </summary>
        public partial class OpenTypeFontStorage
        {
            internal OpenTypeFontStorage(OpenTypeFontStorage? parentStorage = null)
            {
                OTParentStorage = parentStorage;

                // Create the cache instances.
                OTFontSourceCache = new(this);
                OTFontCache = new(this);
                //OTFontDescriptorCache = new(this);
                OTGlyphTypefaceCache = new(this);
                OTFontFamilyCache = new(this);

                // Each instance gets a unique version number.
                Version = _otFontStorageVersionCount++;
            }

            /// <summary>
            /// Gets the font source cache.
            /// </summary>
            public readonly OpenTypeFontSourceCache OTFontSourceCache;

            /// <summary>
            /// Gets the font cache.
            /// </summary>
            public readonly OpenTypeFontCache OTFontCache;

            /// <summary>
            /// Gets the glyph typeface cache.
            /// </summary>
            public readonly OpenTypeGlyphTypefaceCache OTGlyphTypefaceCache;

            /// <summary>
            /// Gets the font family cache.
            /// </summary>
            public readonly OpenTypeFontFamilyCache OTFontFamilyCache;

            public void CheckVersion(int version)
            {
                if (_otFontStorageVersionCount != version)
                {
                    LogHost.Logger.LogCritical("Your font object is outdated because you have reset the font management.");
                    throw new InvalidOperationException("Old instance of an object is used in a newer instance of Globals.");
                }
            }

            // nyi
            public OpenTypeFontStorage? OTParentStorage { get; }

            /// <summary>
            /// Gets the version of this instance.
            /// </summary>
            public int Version { get; }
        }

        /// <summary>
        /// Internal helper class for unit testing.
        /// </summary>
        public class OpenTypeDebugHelper
        {
            public OpenTypeDebugHelper(OpenTypeFontStorage otStorage)
            {
                _otFontStorage = otStorage;
            }

            // --- OpenTypeFontSourceCache ---

            public OpenTypeFontSourceCache OTFontSourceCache => _otFontStorage.OTFontSourceCache;

            public int OTFontSourceCount => _otFontStorage.OTFontSourcesByChecksum.Count;

            // --- OpenTypeFontCache ---

            public OpenTypeFontCache OTFontCache => _otFontStorage.OTFontCache;

            public int OTFontCount => _otFontStorage.OTFontsByTfKey.Count;

            // --- OpenTypeGlyphTypefaceCache ---

            public OpenTypeGlyphTypefaceCache OTGlyphTypefaceCache => _otFontStorage.OTGlyphTypefaceCache;

            public int OTGlyphTypefaceCount => _otFontStorage.OTGlyphTypefaceByKey.Count;

            // --- OpenTypeFontFamilyCache ---

            public OpenTypeFontFamilyCache OTFontFamilyCache => _otFontStorage.OTFontFamilyCache;

            public int OTFontFamilyCount => _otFontStorage.OTFontFamilyByName.Count;

            // --- Test helper ---

            /// <summary>
            /// Checks if all caches are empty.
            /// Returns an empty string on success.
            /// Returns detailed information in case of a mismatch.
            /// </summary>
            public string CheckAllCachesEmpty()
            {
                return CheckAllCaches(0, 0, /*0,*/ 0, 0);
            }

            /// <summary>
            /// Checks if the caches have the expected counts.
            /// Returns an empty string on success.
            /// Returns detailed information in case of a mismatch.
            /// </summary>
            public string CheckAllCaches(int fontSourceCount, int fontFaceCount, /*int fontDescriptorCount,*/ int glyphTypefaceCount, int fontFamilyCount)
            {
                var sb = StringBuilder;
                if (fontSourceCount != OTFontSourceCount)
                    sb.AppendLine($"Font Source Count should be {fontSourceCount}, but is {OTFontSourceCount}.");
                if (fontFaceCount != OTFontCount)
                    sb.AppendLine($"Font Count should be {fontFaceCount}, but is {OTFontCount}.");
                //if (fontDescriptorCount != OTFontDescriptorCount)
                //    sb.AppendLine($"Font Descriptor Count should be {fontDescriptorCount}, but is {OTFontDescriptorCount}.");
                if (glyphTypefaceCount != OTGlyphTypefaceCount)
                    sb.AppendLine($"Glyph Typeface Count should be {glyphTypefaceCount}, but is {OTGlyphTypefaceCount}.");
                if (fontFamilyCount != OTFontFamilyCount)
                    sb.AppendLine($"Font Family Count should be {fontFamilyCount}, but is {OTFontFamilyCount}.");
                if (sb.Length == 0)
                    return "";
                //return $"({OTFontSourceCount},{OTFontFaceCount},{OTFontDescriptorCount},{OTGlyphTypefaceCount},{OTFontFamilyCount}) " + sb;
                return $"({OTFontSourceCount},{OTFontCount},{OTGlyphTypefaceCount},{OTFontFamilyCount}) " + sb;
            }

            readonly OpenTypeFontStorage _otFontStorage;

            StringBuilder StringBuilder
            {
                get
                {
                    if (_stringBuilder == null)
                        return _stringBuilder = new();
                    return _stringBuilder.Clear();
                }
            }
            StringBuilder? _stringBuilder;
        }

        /// <summary>
        /// Creates the debug helper for the current OpenType font storage.
        /// </summary>
        public static OpenTypeDebugHelper CreateDebugHelper() => new(_global.OTFonts);

        static int _otFontStorageVersionCount;
    }
}
