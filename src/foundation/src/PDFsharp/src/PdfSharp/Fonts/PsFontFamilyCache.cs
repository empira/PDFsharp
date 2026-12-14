// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Fonts;
using PdfSharp.Internal;
using PdfSharp.Internal.Threading;
using System.Collections.Concurrent;
using System.Text;

#if GDI
using GdiFontFamily = System.Drawing.FontFamily;
using PdfSharp.Drawing;
#endif
#if WPF
using WpfFontFamily = System.Windows.Media.FontFamily;
#endif

namespace PdfSharp.Fonts
{
    /// <summary>
    /// Caches FontFamilyInternal objects in XGraphics.
    /// </summary>
    class PsFontFamilyCache : PsCacheBase
    {
        internal PsFontFamilyCache(PsGlobals.PsFontStorage storage)
        {
            _storage = storage;
        }

        public FontFamilyInternal? GetFamilyByName(string familyName)
        {
            TryGetFontFamily(familyName, out var family);
            return family;
        }

        /// <summary>
        /// Caches the font family or returns a previously cached one.
        /// </summary>
        public FontFamilyInternal CacheOrGetFontFamily(FontFamilyInternal fontFamily)
        {
            try
            {
                Locks.EnterFontManagement();
                // Recall that a font family is uniquely identified by its case-insensitive name.
                if (TryGetFontFamily(fontFamily.Name, out var existingFontFamily))
                {
#if DEBUG_
                    if (fontFamily.Name == "xxx")
                        _ = typeof(int);
#endif
                    return existingFontFamily;
                }
                TryAddFontFamily(fontFamily.Name, fontFamily);
                return fontFamily;
            }
            finally { Locks.ExitFontManagement(); }
        }

        bool TryAddFontFamily(string key, FontFamilyInternal fontFamily)
        {
            bool success = _storage.PSFontFamiliesByName.TryAdd(key, fontFamily);
            return success;
        }

        bool TryGetFontFamily(string key, [MaybeNullWhen(false)] out FontFamilyInternal fontFamily)
        {
            bool success = _storage.PSFontFamiliesByName.TryGetValue(key, out fontFamily);
            return success;
        }

        readonly PsGlobals.PsFontStorage _storage;

        public string GetFontFamilyCacheState()
        {
            var families = _storage.PSFontFamiliesByName;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("PS internal font family cache -- IFF: Implementation of XFF, based on OT FF\n");
            sb.Append("---------------------------------------------------------------------------\n");
            sb.Append($"Families:   {families.Count,5}\n");
            var names = families.Keys.ToArray();
            Array.Sort(names, StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                var family = families[name];
                var typefaces = family.OTFontFamily.GetGlyphTypefaces().ToArray();

                sb.Append($" Family: »{name}«, X Glyph Typefaces: {typefaces.Length}\n");
                sb.Append("  Style key                      Typeface name                                          GT id  FS id\n");

                var keys = family.OTFontFamily.GetGlyphTypefaceKeys();
                foreach (var key in keys)
                {
                    if (family.OTFontFamily.TryGetGlyphTypeface(key, out var glyphTypeface))
                    {
                        sb.Append($"  {FormatKey(key),(-TfKeyLength)} : {FormatNames(glyphTypeface),(-FaceNameLength)}  {FormatGlyphTypeface(glyphTypeface)}\n");
                    }
                    else
                        Debug.Assert(false);
                }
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
            /// Maps family name to internal font family.
            /// </summary>
            // ReSharper disable once InconsistentNaming
            internal readonly ConcurrentDictionary<string, FontFamilyInternal> PSFontFamiliesByName = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
