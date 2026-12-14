// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Collections.Concurrent;
using static PdfSharp.Internal.OpenType.OtGlobals;

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// A hack to bootstrap the interaction of FontFamily, Typeface, and Font.
    /// THIS IS INTENDED TO BE USED FOR PDFsharp Graphics. DO NOT USE WITH XGraphics!
    /// </summary>
    public class OpenTypeFontRegistry
    {

        enum State  // not yet used
        {
            Created,

            Initializing,

            Ready
        }

        OpenTypeFontFamilyCache _fontFamilyCache;
        OpenTypeGlyphTypefaceCache _glyphTypefaceCache;

        public OpenTypeFontRegistry()
        {
            var storage = OtGlobals.Global.OTFonts;
            if (storage == null)
                throw new InvalidOperationException("storage should not be null.");
            //Debug.Assert(storage != null);
            _fontFamilyCache = storage.OTFontFamilyCache;
            _glyphTypefaceCache = storage.OTGlyphTypefaceCache;
        }

        public OpenTypeGlyphTypeface RegisterFont(OpenTypeFontSource fontSource)
        {
            var font = fontSource.OTFont;
            return RegisterFont(font);
        }

        public OpenTypeGlyphTypeface RegisterGlyphTypeface(OpenTypeGlyphTypeface glyphTypeface,
            string? overrideFamilyName = null, string? overrideFaceName = null,
            OpenTypeFontStyle? overrideStyle = null, OpenTypeFontWeight? overrideWeight = null,
            OpenTypeFontStretch? overrideStretch = null,
            OpenTypeStyleSimulations styleSimulations = OpenTypeStyleSimulations.None)
        {
            return RegisterFont(glyphTypeface.Font, overrideFamilyName, overrideFaceName,
                overrideStyle, overrideWeight, overrideStretch, styleSimulations);
        }

        public OpenTypeGlyphTypeface RegisterFont(OpenTypeFont font,
            string? overrideFamilyName = null, string? overrideFaceName = null,
            OpenTypeFontStyle? overrideStyle = null, OpenTypeFontWeight? overrideWeight = null,
            OpenTypeFontStretch? overrideStretch = null,
            OpenTypeStyleSimulations styleSimulations = OpenTypeStyleSimulations.None)
        {
            var desc = font.FontDescriptor;
            var familyName = overrideFamilyName ?? desc.FamilyName;
            var fontStyle = overrideStyle ?? desc.FontStyle;
            var fontWeight = overrideWeight ?? desc.FontWeight;
            var fontStretch = overrideStretch ?? desc.FontStretch;
            var faceName = overrideFaceName ?? OtNameHelper.ComputeFaceName(fontStyle, fontWeight, fontStretch);
            var (gTfKey, tfKey, styleKey) = OtKeyHelper.ComputeKeys(familyName, fontStyle, fontWeight, fontStretch, styleSimulations);

            var gtf = new OpenTypeGlyphTypeface(familyName, faceName, fontStyle, fontWeight, fontStretch, styleSimulations, font);
            gtf.AddToCaches();

            return gtf;
        }

#if true_   // TODO
        public OpenTypeGlyphTypeface RegisterGlyphTypeface(OpenTypeGlyphTypeface otGlyphTypeface,
            bool isBoldSimulated, bool isItalicSimulated)
        {
            //var variant = otGlyphTypeface.CreateVariant(isBoldSimulated, isItalicSimulated);

            //// Get or create appropriate font family.
            //if (!_fontFamilies.TryGetValue(variant.OTFontDescriptor.FamilyName, out var otFontFamily))
            //{
            //    otFontFamily = new(variant.OTFontDescriptor.FamilyName, otGlyphTypeface);
            //    _fontFamilies.TryAdd(otFontFamily.FamilyName, otFontFamily);
            //}

            ////   var otGlyphTypeface = new OpenTypeGlyphTypeface(font, descr);
            //_otGlyphTypefacesByKey.TryAdd(otGlyphTypeface.GTfKey, otGlyphTypeface);
            //otFontFamily.TryAddGlyphTypeface(otGlyphTypeface/*, style, weight, stretch*/);

            //return variant;
            return null;
        }
#endif

        public IReadOnlyCollection<OpenTypeFontFamily> GetFamilies()
        {
            return _fontFamilyCache.GetFontFamilies();

            //var families = _fontFamilies.Values;
            //return families;
        }

        public OpenTypeFontFamily? GetFamily(string familyName)
        {
            _fontFamilyCache.TryGetFontFamily(familyName, out var fontFamily);
            return fontFamily;

            //_fontFamilies.TryGetValue(familyName, out var fontFamily);
            //// Log: No font family with the name '{familyName}' exists in the current registry.
            //return fontFamily;
        }

        public OpenTypeGlyphTypeface? ResolveTypeface(string familyName, OpenTypeFontStyle style, OpenTypeFontWeight weight, OpenTypeFontStretch stretch)
        {
            if (_fontFamilyCache.TryGetFontFamily(familyName, out var fontFamily))
            {
                var key = OtKeyHelper.ComputeTypefaceStyleKey(style, weight, stretch);
                fontFamily.TryGetGlyphTypeface(key, out var glyphTypeface);
                return glyphTypeface;
            }
            return null;

            //if (_fontFamilies.TryGetValue(familyName, out var family))
            //{
            //    var glyphTypeface = family.ResolveTypeface(style, weight, stretch);
            //    return glyphTypeface;
            //}

            //if (_defaultFamily != null)
            //{
            //    var glyphTypeface = _defaultFamily.ResolveTypeface(style, weight, stretch);
            //    return glyphTypeface;
            //}
            //return null;
        }

        //OpenTypeFontFamily? _defaultFamily;

        //State _state;

        /////// <summary>
        /////// Glyph typefaces by GTFK.
        /////// </summary>
        ////readonly ConcurrentDictionary<string, OpenTypeGlyphTypeface> _otGlyphTypefacesByKey = new(StringComparer.OrdinalIgnoreCase);

        /////// <summary>
        /////// Font families by family name.
        /////// </summary>
        ////readonly ConcurrentDictionary<string, OpenTypeFontFamily> _fontFamilies = new(StringComparer.OrdinalIgnoreCase);
    }
}
