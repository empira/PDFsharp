// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Collections.Concurrent;
using System.Text;
using PdfSharp.Internal.Threading;

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// // TODO
    /// Global table of all OpenType fonts cached by their face name and check sum.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeFontFamilyCache : OpenTypeCacheBase
    {
        internal OpenTypeFontFamilyCache(OtGlobals.OpenTypeFontStorage storage)
        {
            _storage = storage;
        }

        public bool TryAddFontFamily(OpenTypeFontFamily fontFamily)
        {
            bool success = _storage.OTFontFamilyByName.TryAdd(fontFamily.FamilyName, fontFamily);
            return success;
        }

        /// <summary>
        /// Tries to get font by its family name.
        /// </summary>
        public bool TryGetFontFamily(string familyName, [MaybeNullWhen(false)] out OpenTypeFontFamily fontFamily)
        {
            bool success = _storage.OTFontFamilyByName.TryGetValue(familyName, out fontFamily);
            return success;
        }

        public OpenTypeFontFamily GetOrAddFontFamily(string familyName)
        {
            try
            {
                Locks.EnterFontManagement();
                if (TryGetFontFamily(familyName, out var fontFamily))
                    return fontFamily;

                fontFamily = new(familyName, null);
                TryAddFontFamily(fontFamily);
                return fontFamily;
            }
            finally { Locks.ExitFontManagement(); }
        }
        public OpenTypeFontFamily AddToFontFamily(OpenTypeGlyphTypeface otGlyphTypeface)
        {
            try
            {
                Locks.EnterFontManagement();
                if (TryGetFontFamily(otGlyphTypeface.FamilyName, out var fontFamily))
                {
                    fontFamily.TryAddGlyphTypeface(otGlyphTypeface);
                    return fontFamily;
                }

                fontFamily = new(otGlyphTypeface.FamilyName, null);
                TryAddFontFamily(fontFamily);
                return fontFamily;
            }
            finally { Locks.ExitFontManagement(); }
        }

        public OpenTypeFontFamily AddNewFontFamily(OpenTypeFontFamily otFontFamily)
        {
            // TODO We have to merge the families if it already exists...
            if (otFontFamily.GetGlyphTypefaces().Count != 0)
            {
                throw new InvalidOperationException(
                    "A font family must be empty when added to the cache and filled after it is cached.");
            }
            try
            {
                Locks.EnterFontManagement();
                if (TryGetFontFamily(otFontFamily.FamilyName, out var otFontFamilyCheck))
                {
                    return otFontFamilyCheck;
                }
                TryAddFontFamily(otFontFamily);
                return otFontFamily;
            }
            finally { Locks.ExitFontManagement(); }
        }

        public IReadOnlyCollection<OpenTypeFontFamily> GetFontFamilies()
        {
            return [.. _storage.OTFontFamilyByName.Values];
        }

        readonly OtGlobals.OpenTypeFontStorage _storage;

        public string GetFontFamilyCacheState()
        {
            var families = _storage.OTFontFamilyByName;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("OpenType font family cache -- FF: Collection of related glyph typefaces\n");
            sb.Append("-----------------------------------------------------------------------\n");
            sb.Append($"Font Families: {families.Count}, Version: {_storage.Version}\n");

            var names = families.Keys.ToArray();
            Array.Sort(names, StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                var family = families[name];
                var glyphTypefaces = family.GetGlyphTypefaces().ToArray();

                sb.Append($" Family: »{name}«, Glyph Typefaces: {glyphTypefaces.Length}\n");
                sb.Append("  Style key                      Typeface name                                          GT id  FS id\n");

                var keys = family.GetGlyphTypefaceKeys();
                foreach (var key in keys)
                {
                    if (family.TryGetGlyphTypeface(key, out var glyphTypeface))
                        sb.Append($"  {FormatKey(key),(-TfKeyLength)} : {FormatNames(glyphTypeface),(-FaceNameLength)}  {FormatGlyphTypeface(glyphTypeface)}\n");
                    else
                        Debug.Assert(false);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        string DebuggerDisplay
            => Invariant($"OpenTypeFontFamilyCache: Entries={_storage.OTFontFamilyByName.Count}");
    }
}

namespace PdfSharp.Internal.OpenType
{
    partial class OtGlobals
    {
        partial class OpenTypeFontStorage
        {
            /// <summary>
            /// Maps family name to OpenType font family.
            /// </summary>
            internal readonly ConcurrentDictionary<string, OpenTypeFontFamily> OTFontFamilyByName = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
