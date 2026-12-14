// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

// KEEP some time for reference
#if true_  // OpenTypeFontDescriptor is not cached separately anymore.

using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using PdfSharp.Internal.Threading;

namespace PdfSharp.Internal.OpenType
{
    ///// <summary>
    ///// //Global table of all OpenType font descriptor cached by their face name and check sum.
    ///// Manages a cache of fonts cached by their selection key and font source check sum.
    ///// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public class OpenTypeFontDescriptorCache : OpenTypeCacheBase
    {
        internal OpenTypeFontDescriptorCache(OtGlobals.OpenTypeFontStorage storage)
        {
            _storage = storage;
        }

        internal bool TryAddFontDescriptor(string key, OpenTypeFontDescriptor fontDescriptor)
        {
            var success = _storage.OTFontDescriptorsByKey.TryAdd(key, fontDescriptor);
            return success;
        }

        /// <summary>
        /// Tries to get font descriptor by its typeface key.
        /// </summary>
        internal bool TryGetFontDescriptor(string key, [MaybeNullWhen(false)] out OpenTypeFontDescriptor fontDescriptor)
        {
            var success = _storage.OTFontDescriptorsByKey.TryGetValue(key, out fontDescriptor);
            return success;
        }

        public OpenTypeFontDescriptor AddFontDescriptor(OpenTypeFontDescriptor fontDescriptor)
        {
            try
            {
                Locks.EnterFontManagement();
                //var key = font.OTFontSource.FontFaceKey;
                var tfk = fontDescriptor.Key;
                if (TryGetFontDescriptor(tfk, out var fontDescriptorCheck))
                {
                    throw new NotImplementedException();
                    //if (fontDescriptorCheck.CheckSum != font.CheckSum)
                    //    throw new InvalidOperationException("OpenTypeFont with same signature but different bytes.");
                    //return fontDescriptorCheck;
                }
                TryAddFontDescriptor(tfk, fontDescriptor);
                //_storage.OTFontsByChecksum.TryAdd(font.CheckSum, font);
                return fontDescriptor;
            }
            finally { Locks.ExitFontManagement(); }
        }

        readonly OtGlobals.OpenTypeFontStorage _storage;

        public string GetFontDescriptorCacheState()
        {
            var descriptors = _storage.OTFontDescriptorsByKey;
            var sb = new StringBuilder();

            sb.Append("════════════════════════════════════════════════════════════════════════════════════════════════════\n");
            sb.Append("OpenType font descriptor cache -- FD: Low level API to a font\n");
            sb.Append("------------------------------ TO BE DELETED\n");
            sb.Append($"Font Descriptors: {descriptors.Count}, Version: {_storage.Version}\n");

            var tfKeys = descriptors.Keys.ToArray();
            Array.Sort(tfKeys, (l, r)
                => String.Compare(descriptors[l].OTFamilyName, descriptors[r].OTFamilyName, StringComparison.OrdinalIgnoreCase));

            sb.Append("  Typeface key                   Desc name ⇒ OT name\n");
            foreach (var tfKey in tfKeys)
            {
                var descriptor = descriptors[tfKey];
                //sb.Append($"  {checkSum % 99991,5}: “{Names(item)}” (glyphs: {item.GlyphCount})\n");
                //sb.Append($"  {FormatKey(tfKey),(-TfKeyLength)} : {FormatNames(descriptor),(-FaceNameLength)} glyphs: {descriptor.GlyphCount,5}\n");
                // »Dummy|N|400|5«            : “Dummy·Regular”  => “Segue WP·Regular”           fsref 4
                //sb.Append($"  {FormatKey(tfKey),(-TfKeyLength)} : {FormatNames(descriptor),(-FaceNameLength)} gc_{descriptor.GlyphCount,5} FS_{descriptor.Font.OTFontSource.InstanceNumber}\n");
                sb.Append($"  {FormatKey(tfKey),(-TfKeyLength)} : {FormatFamFaceName(descriptor),(-FaceNameLength)} {FormatFontSource(descriptor.Font.OTFontSource)}\n");
                // TODO MOVE TO GLYPHTYPEFACE
                if (descriptor.OTFamilyName != descriptor.OTFamilyName || descriptor.OTSubfamilyName != descriptor.OTSubfamilyName)
                    sb.Append($"                              => {FormatOtFamFaceName(descriptor),(-FaceNameLength)}\n");
            }
            return sb.ToString();
        }

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        // Re/Sharper disable UnusedMember.Local
        static string DebuggerDisplay
        // Re/Sharper restore UnusedMember.Local
            => String.Format(CultureInfo.InvariantCulture, "Font descriptors: {0}", OtGlobals.Global.OTFonts.OTFontByTfKey.Count);
    }
}

namespace PdfSharp.Internal.OpenType
{
    partial class OtGlobals
    {
        partial class OpenTypeFontStorage
        {
            /// <summary>
            /// Maps font key to OpenType font.
            /// </summary>
            internal readonly ConcurrentDictionary<string, OpenTypeFontDescriptor> OTFontDescriptorsByKey = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
#endif
