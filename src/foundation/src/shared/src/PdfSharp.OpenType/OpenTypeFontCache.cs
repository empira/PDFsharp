// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using PdfSharp.Internal.Threading;

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// //Global table of all OpenType fonts cached by their face name and check sum.
    /// Manages a cache of fonts cached by their selection key and font source check sum.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeFontCache : OpenTypeCacheBase
    {
        internal OpenTypeFontCache(OtGlobals.OpenTypeFontStorage storage)
        {
            _storage = storage;
        }

        //public bool TryAddFont(string tfKey, OpenTypeFont font)
        public bool TryAddFont(OpenTypeFont font)
        {
            var success = _storage.OTFontsByTfKey.TryAdd(font.Key, font);
            return success;
        }

        /// <summary>
        /// Tries to get font by its typeface key.
        /// </summary>
        public bool TryGetFont(string tfKey, [MaybeNullWhen(false)] out OpenTypeFont font)
        {
            var success = _storage.OTFontsByTfKey.TryGetValue(tfKey, out font);
            return success;
        }

        public OpenTypeFont AddFont(OpenTypeFont font)
        {
            try
            {
                Locks.EnterFontManagement();
                var key = font.Key;
                if (TryGetFont(key, out var fontCheck))
                {
                    if (fontCheck.FontSource.Checksum != font.FontSource.Checksum)
                        throw new InvalidOperationException("OpenTypeFont with same signature but different bytes.");

                    // Return the already checked one.
                    return fontCheck;
                }
                TryAddFont(font);
                return font;
            }
            finally { Locks.ExitFontManagement(); }
        }

        readonly OtGlobals.OpenTypeFontStorage _storage;

        public string GetFontCacheState()
        {
            var fonts = _storage.OTFontsByTfKey;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("OpenType font (face) cache -- F: The decompiled OpenType font tables plus font descriptor\n");
            sb.Append("-----------------------------------------------------------------------------------------\n");
            sb.Append($"Fonts: {fonts.Count}, Version: {_storage.Version}\n");

            var tfKeys = fonts.Keys.ToArray();
            Array.Sort(tfKeys, StringComparer.OrdinalIgnoreCase);

            sb.Append("  Key                            OT name                                               Glyphs  FS id\n");
            foreach (var tfKey in tfKeys)
            {
                var item = fonts[tfKey];
                //sb.Append($"  {FormatKey(tfKey),(-TfKeyLength)} : {FormatNames(item),(-FaceNameLength)} glyphs: {item.GlyphCount,5}\n");
                sb.Append($"  {FormatKey(tfKey),(-TfKeyLength)} : {FormatNames(item),(-FaceNameLength)} {FormatFontSource(item.FontSource)}\n");
            }
            return sb.ToString();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        string DebuggerDisplay
            => Invariant($"OpenTypeFontCache: Entries={_storage.OTFontsByTfKey.Count}");
    }
}

namespace PdfSharp.Internal.OpenType
{
    partial class OtGlobals
    {
        partial class OpenTypeFontStorage
        {
            /// <summary>
            /// Maps typeface key to OpenType font.
            /// </summary>
            // Future: If we have more than one font for a font source (font collection) each font is added
            internal readonly ConcurrentDictionary<string, OpenTypeFont> OTFontsByTfKey = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
