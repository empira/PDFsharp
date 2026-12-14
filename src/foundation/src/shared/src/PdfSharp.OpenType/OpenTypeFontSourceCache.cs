// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using PdfSharp.Internal.Threading;
using System.Collections.Concurrent;
using System.Drawing;
using System.Text;
using System.Xml.Linq;

// Re-Sharper disable RedundantNameQualifier

// v7.0 TODO review

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Provides functionality to map a font source checksum to a font source.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeFontSourceCache : OpenTypeCacheBase
    {
        internal OpenTypeFontSourceCache(OtGlobals.OpenTypeFontStorage storage)
        {
            _storage = storage;
        }

        // DELETE
        ///// <summary>
        ///// Gets the bytes of a physical font with specified face name.
        ///// </summary>
        //public static OpenTypeFontSource GetFontSourceByFontName(string fontName)
        //{
        //    if (OpenTypeGlobals.Global.OTFonts.FontSourcesByName.TryGetValue(fontName, out var fontSource))
        //        return fontSource;

        //    Debug.Assert(false, $"An XFontSource with the name '{fontName}' does not exist.");
        //    return null!;
        //}

        ///// <summary>
        ///// Gets the bytes of a physical font with specified face name.
        ///// </summary>
        //public static OpenTypeFontSource GetFontSourceByTypefaceKey(string typefaceKey)
        //{
        //    if (OpenTypeGlobals.Global.OTFonts.FontSourcesByName.TryGetValue(typefaceKey, out var fontSource))
        //        return fontSource;

        //    Debug.Assert(false, $"An XFontSource with the typeface key '{typefaceKey}' does not exist.");
        //    return null!;
        //}

        public bool TryAddFontSource(ulong checksum, OpenTypeFontSource fontSource)
        {
            bool success = _storage.OTFontSourcesByChecksum.TryAdd(checksum, fontSource);
            return success;
        }

        /// <summary>
        /// Attempts to get the font source by its checksum.
        /// </summary>
        public bool TryGetFontSource(ulong checksum, [MaybeNullWhen(false)] out OpenTypeFontSource fontSource)
        {
            bool success = _storage.OTFontSourcesByChecksum.TryGetValue(checksum, out fontSource);
            return success;
        }

        ///// <summary>
        ///// Gets a value indicating whether at least one font source was created.
        ///// </summary>
        //public bool HasFontSources => _storage.OTFontSourcesByTypefaceKey.Count > 0;

        /// <summary>
        /// Caches a font source under its checksum.
        /// If the specified font source already exists the existing one is immediately returned.
        /// Otherwise, the specified one is cached and the font(s) is/are created.
        /// </summary>
        public OpenTypeFontSource CacheFontSource(OpenTypeFontSource fontSource)
        {
            // Move code for font creation to font source.
            try
            {
                Locks.EnterFontManagement();
                // Check whether an identical font source with a different face name already exists.
                if (TryGetFontSource(fontSource.Checksum, out var existingFontSource))
                {
#if DEBUG
                    // Fonts have same length and check sum. Now check byte by byte identity.
                    int length = fontSource.Bytes.Length;
                    for (int idx = 0; idx < length; idx++)
                    {
                        if (existingFontSource.Bytes[idx] != fontSource.Bytes[idx])
                        {
                            //Debug.Assert(false,"Two fonts with identical checksum found.");
                            break;
                            //goto FontsAreNotIdentical;
                        }
                    }
                    Debug.Assert(existingFontSource.OTFont != null);
#endif
                    return existingFontSource;

                    //FontsAreNotIdentical:
                    //// Incredible rare case: Two different fonts have the same size and check sum.
                    //// Give the new one a new key until it do not clash with an existing one.
                    //while (FontSourcesByKey.ContainsKey(fontSource.Key))
                    //    fontSource.IncrementKey();
                }

                //OpenTypeFont? font = fontSource.OTFont;
                //if (font == null!)  // TODO Isn’t that always the case???
                //{
                //    // Case: The OpenTypeFontSource has no OpenTypeFont.
                //    // The font cannot be in a cache, because the font source would be in the 
                //    // font source cache in the first place. So create and cache a new OpenTypeFont.
                //    fontSource.OTFont = OpenTypeFont.GetOrCreateFrom(fontSource, true);
                //}
                TryAddFontSource(fontSource.Checksum, fontSource);
                return fontSource;
            }
            finally { Locks.ExitFontManagement(); }
        }

#if true_ // KEEP some time
        // DELETE?
        /// <summary>
        /// Caches a font source under its face name and its key.
        /// </summary>
        public OpenTypeFontSource CacheNewFontSource(string typefaceKey, OpenTypeFontSource otFontSource)
        {
            Debug.Assert(typefaceKey.Contains('|'));
            // Debug.Assert(!FontSourcesByFaceName.ContainsKey(otFontSource.FaceName));

            // Check whether an identical font source with a different face name already exists.
            if (_storage.OTFontSourcesByHashKey.TryGetValue(otFontSource.Checksum, out var existingFontSource))
            {
                //// Fonts have same length and check sum. Now check byte by byte identity.
                //int length = otFontSource.Bytes.Length;
                //for (int idx = 0; idx < length; idx++)
                //{
                //    if (existingFontSource.Bytes[idx] != otFontSource.Bytes[idx])
                //    {
                //        goto FontsAreNotIdentical;
                //    }
                //}
                return existingFontSource;

                ////// The bytes are really identical. Register font source again with the new face name
                ////// but return the existing one to save memory.
                ////FontSourcesByFaceName.Add(otFontSource.FaceName, existingFontSource);
                ////return existingFontSource;

                //FontsAreNotIdentical:
                //// Incredible rare case: Two different fonts have the same size and check sum.
                //// Give the new one a new key until it do not clash with an existing one.
                //while (FontSourcesByKey.ContainsKey(otFontSource.Key))
                //    otFontSource.IncrementKey();
            }

            OpenTypeFont font = otFontSource.OTFont;
            if (font == null!)
            {
                font = OpenTypeFont.GetOrCreateFrom(otFontSource);
                otFontSource.OTFont = font;  // Also sets the font name in otFontSource
            }

            //OtGlobals.Global.OTFonts.OTFontSourcesByTypefaceKey.TryAdd(typefaceKey, otFontSource);
            //OtGlobals.Global.OTFonts.OTFontSourcesByTypefaceKey.TryAdd(otFontSource.FontFaceKey, otFontSource);
            OtGlobals.Global.OTFonts.OTFontSourcesByHashKey.TryAdd(otFontSource.Checksum, otFontSource);

            return otFontSource;
        }
#endif

        //public void CacheExistingFontSourceWithNewTypefaceKey(string typefaceKey, OpenTypeFontSource fontSource)
        //{
        //    Debug.Assert(typefaceKey.Contains('|'));
        //    try
        //    {
        //        Locks.EnterFontManagement();
        //        _storage.OTFontSourcesByTypefaceKey.TryAdd(typefaceKey, fontSource);
        //    }
        //    finally { Locks.ExitFontManagement(); }
        //}

        readonly OtGlobals.OpenTypeFontStorage _storage;

        public string GetFontSourceCacheState()
        {
            var fontSources = _storage.OTFontSourcesByChecksum;
            //var byFontFaceKey = _storage.OTFontSourcesByTypefaceKey;
            var sb = new StringBuilder();

            //sb.Append("╔════════════════════════════════════════════════════════════════════════╗\n");
            //sb.Append("‖ OpenType font source cache                                             ‖\n");
            //sb.Append("╚════════════════════════════════════════════════════════════════════════╝\n");

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("OpenType font source cache -- FS: The bytes[] from a font file\n");
            sb.Append("--------------------------------------------------------------\n");
            sb.Append($"Font Sources: {fontSources.Count}, Version: {_storage.Version}\n");

            var checksums = fontSources.Keys.ToArray();
            Array.Sort(checksums,
                (l, r) => String.Compare(fontSources[l].OTFont.FullFaceName, fontSources[r].OTFont.FullFaceName, StringComparison.OrdinalIgnoreCase));

            sb.Append("  Checksum                       OT name                                               Glyphs  FS id\n");
            foreach (var checksum in checksums)
            {
                var item = fontSources[checksum];
                sb.Append($"  {FormatChecksum(checksum)}                     : {FormatNames(item.OTFont),(-FaceNameLength)} {FormatFontSource(item)}\n");
            }
            return sb.ToString();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        string DebuggerDisplay
            => Invariant($"OpenTypeFontSourceCache: Entries={_storage.OTFontSourcesByChecksum.Count}");
    }
}

namespace PdfSharp.Internal.OpenType
{
    partial class OtGlobals
    {
        partial class OpenTypeFontStorage
        {
            /// <summary>
            /// Maps font source checksum to a font source.
            /// </summary>
            internal readonly ConcurrentDictionary<ulong, OpenTypeFontSource> OTFontSourcesByChecksum = [];
        }
    }
}