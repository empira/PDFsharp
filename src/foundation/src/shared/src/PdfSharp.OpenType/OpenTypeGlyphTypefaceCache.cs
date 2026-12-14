// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
//using PdfSharp.Internal.Threading;

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Global table of all OpenType glyph typefaces cached by their face name and check sum.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeGlyphTypefaceCache : OpenTypeCacheBase
    {
        internal OpenTypeGlyphTypefaceCache(OtGlobals.OpenTypeFontStorage storage)
        {
            _storage = storage;
        }

        public bool TryAddGlyphTypeface(OpenTypeGlyphTypeface otGlyphTypeface)
        {
            bool success1 = _storage.OTGlyphTypefaceByKey.TryAdd(otGlyphTypeface.GTfKey, otGlyphTypeface);
            bool success2 = _storage.OTGlyphTypefaceByKey.TryAdd(otGlyphTypeface.TfKey, otGlyphTypeface);
            return success1 && success2;
        }

        /// <summary>
        /// Tries to get an OpenTypeGlyphTypeface by its typeface key.
        /// </summary>
        public bool TryGetGlyphTypeface(string gTfKey, [MaybeNullWhen(false)] out OpenTypeGlyphTypeface otGlyphTypeface)
        {
            bool success = _storage.OTGlyphTypefaceByKey.TryGetValue(gTfKey, out otGlyphTypeface);
            return success;
        }

        readonly OtGlobals.OpenTypeFontStorage _storage;

        public string GetGlyphTypefaceCacheState()
        {
            var glyphTypefaces = _storage.OTGlyphTypefaceByKey;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("OpenType glyph typeface cache -- GTf: High level API, style simulations\n");
            sb.Append("-----------------------------------------------------------------------\n");
            sb.Append($"Glyph Typefaces: {glyphTypefaces.Count}, Version: {_storage.Version}\n");

            var gtfKeys = glyphTypefaces.Keys.ToArray();
            Array.Sort(gtfKeys, StringComparer.OrdinalIgnoreCase);

            sb.Append("  Typeface key                   Typeface name (=> OT name)                             GT id  FS id\n");
            foreach (var gtfKey in gtfKeys)
            {
                var glyphTypeface = glyphTypefaces[gtfKey];
                sb.Append($"  {FormatKey(gtfKey),(-TfKeyLength)} : {FormatNames(glyphTypeface),(-FaceNameLength)}  {FormatGlyphTypeface(glyphTypeface)}\n");
                if (glyphTypeface.FamilyName != glyphTypeface.FontDescriptor.FamilyName || glyphTypeface.FaceName != glyphTypeface.FontDescriptor.SubfamilyName)
                {
                    string baseName = FormatNames(glyphTypeface.FontDescriptor).TrimEnd() + OtKeyHelper.ComputeStyleSimulationsKey(glyphTypeface.StyleSimulations);
                    //sb.Append($"                     => based on {FormatNames(glyphTypeface.FontDescriptor),(-FaceNameLength)}\n");
                    sb.Append($"                     => based on {baseName}\n");
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        string DebuggerDisplay
            => Invariant($"GetGlyphTypefaceCacheState: Entries={_storage.OTGlyphTypefaceByKey.Count}");
    }
}

namespace PdfSharp.Internal.OpenType
{
    partial class OtGlobals
    {
        partial class OpenTypeFontStorage
        {
            /// <summary>
            /// Maps glyph typeface key to OpenType glyph typeface.
            /// </summary>
            internal readonly ConcurrentDictionary<string, OpenTypeGlyphTypeface> OTGlyphTypefaceByKey = [];
        }
    }
}
