// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Drawing;
using PdfSharp.Internal;
//using PdfSharp.Internal.OpenType;
using PdfSharp.Internal.Threading;
using System.Collections.Concurrent;
using System.Text;
#if GDI
using GdiFontFamily = System.Drawing.FontFamily;
#endif
#if WPF
using WpfFontFamily = System.Windows.Media.FontFamily;
#endif

namespace PdfSharp.Fonts
{
    /// <summary>
    /// Caches XFontSource objects in XGraphics.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    class PsFontSourceCache : PsCacheBase
    {
        internal PsFontSourceCache(PsGlobals.PsFontStorage storage)
        {
            _storage = storage;
        }

        // DELETE 26-12-31
        ///// <summary>
        ///// Gets the bytes of a physical font with specified face name.
        ///// </summary>
        //public XFontSource GetFontSourceByKey(string key)
        //{
        //    var cacheDump = FontFactory.GetFontCachesState();

        //    if (TryGetFontSource(key, out var fontSource))
        //        return fontSource;

        //    Debug.Assert(false, $"An XFontSource with the name '{key}' does not exist.");
        //    return null;
        //}

        //public bool TryGetFontSourceByChecksum(ulong checksum, [MaybeNullWhen(false)] out XFontSource fontSource)
        //{
        //    bool success = _storage.PSFontSourcesByChecksum.TryGetValue(checksum, out fontSource);
        //    return success;
        //}

        ///// <summary>
        ///// Tries to get a font source by its key.
        ///// The key can be a typeface key, a glyph typeface key, oor a face name from a font resolver.
        ///// </summary>
        //public bool TryGetFontSourceByKey(string key, [MaybeNullWhen(false)] out XFontSource source)
        //{
        //    //Debug.Assert(typefaceKey.Contains('|'));
        //    //Debug.Assert(!typefaceKey.Contains('/'));
        //    return _storage.PSFontSourcesByFaceName_REVIEW_.TryGetValue(key, out source);
        //}

        /// <summary>
        /// Caches a font source under its checksum and its typeface key.
        /// If an instance with the same checksum already exists, the existing instance is returned.
        /// </summary>
        public XFontSource CacheFontSource(XFontSource fontSource)  // REVIEW
        {
            try
            {
                Locks.EnterFontManagement();
                // Check whether an identical font source with the same checksum already exists.
                //if (_storage.PSFontSourcesCache.TryGetValue(fontSource.Checksum, out var existingFontSource))
                if (TryGetFontSource(fontSource.Checksum, out var existingFontSource))
                {
#if DEBUG_ // I don’t care about this case.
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
                    // Return the already cached one.
                    return existingFontSource;

                    //FontsAreNotIdentical:
                    //// Incredible rare case: Two different fonts have the same size and check sum.
                    //// Give the new one a new key until it do not clash with an existing one.
                    //while (FontSourcesByKey.ContainsKey(fontSource.Key))
                    //    fontSource.IncrementKey();
                }

                Debug.Assert(fontSource.OTFont is not null);

                TryAddFontSource(fontSource);
                TryAddFontSource(fontSource.Key, fontSource);
                return fontSource;
            }
            finally { Locks.ExitFontManagement(); }
        }

        // DELETE 26-12-31
        ///// <summary>
        ///// Caches a font source under its face name and its key.
        ///// </summary>
        //public XFontSource CacheNewFontSource(string typefaceKey, XFontSource fontSource)  // REVIEW
        //{
        //    Debug.Assert(typefaceKey.Contains('|'));
        //    Debug.Assert(!typefaceKey.Contains('/'));
        //    // Debug.Assert(!FontSourcesByFaceName.ContainsKey(fontSource.FaceName));

        //    // Check whether an identical font source with a different face name already exists.
        //    if (TryGetFontSource(fontSource.Checksum, out var existingFontSource))
        //    {
        //        //// Fonts have same length and check sum. Now check byte by byte identity.
        //        //int length = fontSource.Bytes.Length;
        //        //for (int idx = 0; idx < length; idx++)
        //        //{
        //        //    if (existingFontSource.Bytes[idx] != fontSource.Bytes[idx])
        //        //    {
        //        //        goto FontsAreNotIdentical;
        //        //    }
        //        //}
        //        return existingFontSource;

        //        ////// The bytes are really identical. Register font source again with the new face name
        //        ////// but return the existing one to save memory.
        //        ////FontSourcesByFaceName.Add(fontSource.FaceName, existingFontSource);
        //        ////return existingFontSource;

        //        //FontsAreNotIdentical:
        //        //// Incredible rare case: Two different fonts have the same size and check sum.
        //        //// Give the new one a new key until it do not clash with an existing one.
        //        //while (FontSourcesByKey.ContainsKey(fontSource.Key))
        //        //    fontSource.IncrementKey();
        //    }

        //    OpenTypeFont otFont = fontSource.OTFont;
        //    if (Equals(otFont, null))
        //    {
        //        otFont = OpenTypeFont.GetOrCreateFrom(fontSource.OTFontSource, true);
        //        fontSource.OTFont = otFont;  // Also sets the font name in fontSource
        //    }

        //    //_storage.PSFontSourcesByFaceName_REVIEW_.TryAdd(typefaceKey, fontSource);
        //    //_storage.PSFontSourcesByFaceName_REVIEW_.TryAdd(fontSource.Key, fontSource);
        //    //_storage.PSFontSourcesByChecksum.TryAdd(fontSource.Checksum, fontSource);
        //    TryAddFontSource(typefaceKey, fontSource);
        //    TryAddFontSource(fontSource.Key, fontSource);
        //    TryAddFontSource(fontSource);

        //    return fontSource;
        //}

        /// <summary>
        /// Tries the add font source by its checksum.
        /// </summary>
        public bool TryAddFontSource(XFontSource fontSource)
        {
            Debug.Assert(fontSource.Checksum != 0);
            bool success = _storage.PSFontSourcesByChecksum.TryAdd(fontSource.Checksum, fontSource);
            return success;
        }

        /// <summary>
        /// Tries the add font source by a GTfK.
        /// </summary>
        public bool TryAddFontSource(string key, XFontSource fontSource)
        {
            bool success = _storage.PSFontSourcesByFaceName.TryAdd(key, fontSource);
            return success;
        }

        /// <summary>
        /// Tries to get a font source by its key.
        /// The key can be a typeface key, a glyph typeface key, oor a face name from a font resolver.
        /// </summary>
        public bool TryGetFontSource(ulong checksum, [MaybeNullWhen(false)] out XFontSource fontSource)
        {
            bool success = _storage.PSFontSourcesByChecksum.TryGetValue(checksum, out fontSource);
            return success;
        }

        public bool TryGetFontSource(string key, [MaybeNullWhen(false)] out XFontSource fontSource)
        {
            bool success = _storage.PSFontSourcesByFaceName.TryGetValue(key, out fontSource);
            return success;
        }

        /// <summary>
        /// Gets a value indicating whether at least one font source was created.
        /// </summary>
        public bool HasFontSources => _storage.PSFontSourcesByFaceName.Count > 0;

        readonly PsGlobals.PsFontStorage _storage;

        public string GetFontSourceCacheState()
        {
            var byChecksum = _storage.PSFontSourcesByChecksum;
            var byFontFaceKey_ = _storage.PSFontSourcesByFaceName;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("PS font source cache -- XFS: Shallow wrapper of OT FS\n");
            sb.Append("-----------------------------------------------------\n");
            sb.Append($"Sources:    {byChecksum.Count,5}\n");
            sb.Append($"Face names: {byFontFaceKey_.Count,5}\n");

            var checksums = byChecksum.Keys.ToArray();
            Array.Sort(checksums, (l, r)
                => String.Compare(byChecksum[l].OTFont.FullFaceName, byChecksum[r].OTFont.FullFaceName, StringComparison.OrdinalIgnoreCase));

            sb.Append($"Sources ({byChecksum.Count})\n");
            sb.Append("  Checksum                       OT name                                               Glyphs  FS id\n");
            foreach (var checksum in checksums)
            {
                var otFont = byChecksum[checksum].OTFont;
                sb.Append($"  {FormatChecksum(checksum)}                     : {FormatNames(otFont.FontDescriptor),(-FaceNameLength)} {FormatFontSource(otFont.FontSource)}\n");
            }

            sb.Append($"Faces ({byFontFaceKey_.Count})\n");
            var faceKeys = byFontFaceKey_.Keys.ToArray();
            Array.Sort(faceKeys, StringComparer.OrdinalIgnoreCase);
            sb.Append("  Key                            OT name                                               Glyphs  FS id\n");
            foreach (var key in faceKeys)
            {
                var xFontSource = byFontFaceKey_[key];
                sb.Append($"  {FormatKey(key),(-TfKeyLength)} : {FormatNames(xFontSource.OTFont),(-FaceNameLength)} {FormatFontSource(xFontSource.OTFontSource)}\n");
            }
            return sb.ToString();
        }

        internal string DebuggerDisplay
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append("PsFontSourceCache:");
                foreach (var item in _storage.PSFontSourcesByChecksum)
                {
                    sb.AppendFormat(" 00", item.Key);
                }
                foreach (var item in _storage.PSFontSourcesByFaceName)
                {
                    sb.Append(" ");
                    sb.Append(item.Key);
                }
                return sb.ToString();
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
            /// Maps font source checksum to XFontSource.
            /// </summary>
            // ReSharper disable once InconsistentNaming
            internal readonly ConcurrentDictionary<ulong, XFontSource> PSFontSourcesByChecksum = [];

            /// <summary>
            /// //Maps typeface key or font name to font source.
            /// Maps the face name from a font resolver to font source.
            /// </summary>
            // ReSharper disable once InconsistentNaming
            internal readonly ConcurrentDictionary<string, XFontSource> PSFontSourcesByFaceName = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
