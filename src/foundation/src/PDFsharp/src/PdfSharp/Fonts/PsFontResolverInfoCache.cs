// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Fonts;
using PdfSharp.Internal;
using System.Collections.Concurrent;
using System.Text;

namespace PdfSharp.Fonts
{
    /// <summary>
    /// Caches FontResolverInfo objects.
    /// </summary>
    class PsFontResolverInfoCache : PsCacheBase
    {
        internal PsFontResolverInfoCache(PsGlobals.PsFontStorage storage)
        {
            _storage = storage;
        }

        internal bool TryAddFontResolverInfo(string key, FontResolverInfo fontResolverInfo)
        {
            bool success = _storage.FontResolverInfosByKey.TryAdd(key, fontResolverInfo);
            return success;
        }

        internal bool TryGetFontResolverInfo(string key, [MaybeNullWhen(false)] out FontResolverInfo fontResolverInfo)
        {
            bool success = _storage.FontResolverInfosByKey.TryGetValue(key, out fontResolverInfo);
            return success;
        }

        readonly PsGlobals.PsFontStorage _storage;

        public string GetFontResolverInfoCacheState()
        {
            var infos = _storage.FontResolverInfosByKey;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("PS font resolver info cache -- FRI: Info object returned from a font resolver\n");
            sb.Append("-----------------------------------------------------------------------------\n");
            sb.Append($"Resolver infos: {infos.Count,5}\n");

            var keys = infos.Keys.ToArray();
            Array.Sort(keys, Compare);

            sb.Append("  Font resolver key              Info:              Face name   Simulations\n");
            foreach (var key in keys)
            {
                var item = infos[key];

                ////    var gt = infos[key];
                ////    sb.Append($"  {gt.OTGlyphTypeface.Key}: “{Names(gt.OTGlyphTypeface)}” (glyphs: {gt.OTFont.GlyphCount})\n");
                //sb.AppendFormat("  {0}: {1}\n", key, PsGlobals.Global.Fonts.FontResolverInfosByName[key].DebuggerDisplay);
                //sb.Append($"  {FormatKey(key),(-TfKeyLength)} : {FormatNames(item.OTFont),(-FaceNameLength)} glyphs: {item.OTFont.GlyphCount,5}\n");
                sb.Append($"  {FormatKey(key),(-TfKeyLength)} : “{item.DebuggerDisplay}”\n");
            }
            return sb.ToString();

            // Sort font resolver face names first.
            static int Compare(string l, string r)
            {
                bool lPlus = l.Contains('+');
                bool rPlus = r.Contains('+');
                if (lPlus)
                {
                    if (!rPlus)
                        return -1;
                }
                else
                {
                    if (rPlus)
                        return 1;
                }
                return String.CompareOrdinal(l, r);
            }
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
            /// Maps font resolver face name or an XGTfK to font resolver info.
            /// </summary>
            internal readonly ConcurrentDictionary<string, FontResolverInfo> FontResolverInfosByKey = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
