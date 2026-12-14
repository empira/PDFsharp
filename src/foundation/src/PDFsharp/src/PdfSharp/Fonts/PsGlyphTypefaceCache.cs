// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Drawing;
using PdfSharp.Internal;
using System.Collections.Concurrent;
using System.Text;

namespace PdfSharp.Fonts
{
    /// <summary>
    /// Caches XGlyphTypeface objects in XGraphics.
    /// </summary>
    class PsGlyphTypefaceCache : PsCacheBase
    {
        internal PsGlyphTypefaceCache(PsGlobals.PsFontStorage storage)
        {
            _storage = storage;
        }

        internal bool TryAddGlyphTypeface(XGlyphTypeface glyphTypeface)
        {
            Debug.Assert(!_storage.PSGlyphTypefacesByKey.ContainsKey(glyphTypeface.GTfKey));
            bool success1 = _storage.PSGlyphTypefacesByKey.TryAdd(glyphTypeface.GTfKey, glyphTypeface);
            bool success2 = _storage.PSGlyphTypefacesByKey.TryAdd(glyphTypeface.TfKey, glyphTypeface);
            return success1 && success2;
        }

        internal bool TryGetGlyphTypeface(string key, [MaybeNullWhen(false)] out XGlyphTypeface glyphTypeface)
        {
            bool result = _storage.PSGlyphTypefacesByKey.TryGetValue(key, out glyphTypeface);
            return result;
        }

        readonly PsGlobals.PsFontStorage _storage;

        public string GetGlyphTypefaceCacheState()
        {
            var xGlyphTypefaces = _storage.PSGlyphTypefacesByKey;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("PS glyph typeface cache -- XGTf: PS wrapper for OT glyph typeface\n");
            sb.Append("-----------------------------------------------------------------\n");
            sb.Append($"Typefaces: {xGlyphTypefaces.Count,5}\n");

            var keys = xGlyphTypefaces.Keys.ToArray();
            Array.Sort(keys, StringComparer.OrdinalIgnoreCase);

            sb.Append("  Glyph typeface key             Typeface name                                         Glyphs  FS id\n");
            foreach (var key in keys)
            {
                var xgt = xGlyphTypefaces[key];
                sb.Append($"  {FormatKey(key),(-TfKeyLength)} : {FormatNames(xgt.OtGlyphTypeface),(-FaceNameLength)} {FormatFontSource(xgt.OtGlyphTypeface.Font.FontSource)}\n");
            }
            return sb.ToString();
        }
    }
}

namespace PdfSharp.Internal
{
    partial class PsGlobals
    {
        partial class PsFontStorage
        {
            /// <summary>
            /// Maps glyph typeface key to XGraphics glyph typeface.
            /// </summary>
            // ReSharper disable once InconsistentNaming
            internal readonly ConcurrentDictionary<string, XGlyphTypeface> PSGlyphTypefacesByKey = new(StringComparer.Ordinal);
        }
    }
}
