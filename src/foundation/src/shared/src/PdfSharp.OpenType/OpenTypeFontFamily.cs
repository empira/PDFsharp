// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

//#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

using System.Collections.Concurrent;
using System.Collections.ObjectModel;

// v7.0 TODO review

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Represents a family of related fonts that share the same family name,
    /// but that differ in features.
    /// Because the current implementation does not support composite fonts a font family
    /// contains glyph typefaces directly and is not composed of family typefaces.
    /// </summary>
    public class OpenTypeFontFamily
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeFontFamily"/> class.
        /// </summary>
        public OpenTypeFontFamily(string name, OpenTypeGlyphTypeface? otGlyphTypeface)
        {
            FamilyName = name;
            if (otGlyphTypeface != null)
            {
                _referenceGlyphTypeface = otGlyphTypeface;
                _glyphTypefaces.TryAdd(otGlyphTypeface.StyleKey, otGlyphTypeface);
            }
        }

        /// <summary>
        /// Adds the specified glyph typeface to this instance.
        /// </summary>
        public bool TryAddGlyphTypeface(OpenTypeGlyphTypeface glyphTypeface)
        {
            if (!FamilyName.Equals(glyphTypeface.FamilyName, StringComparison.InvariantCultureIgnoreCase))
                throw new InvalidOperationException($"The family name of the glyph typeface ('{glyphTypeface.FamilyName}') does not match the name of this font family ('{FamilyName}')..");
#if DEBUG
            var styleKey = OtKeyHelper.ComputeTypefaceStyleKey(glyphTypeface.Style, glyphTypeface.Weight, glyphTypeface.Stretch);
            Debug.Assert(styleKey == glyphTypeface.StyleKey);
#endif
            bool success = _glyphTypefaces.TryAdd(glyphTypeface.StyleKey, glyphTypeface);

            if (success)
            {
                // Set null to enforce reevaluation.
                _referenceGlyphTypeface = null;
            }
            return success;
        }

        /// <summary>
        /// Tries the get glyph typeface based on a selection key.
        /// </summary>
        public bool TryGetGlyphTypeface(string key, [MaybeNullWhen(false)] out OpenTypeGlyphTypeface glyphTypeface)
        {
            bool success = _glyphTypefaces.TryGetValue(key, out glyphTypeface);
            return success;
        }

        /// <summary>
        /// Gets a read only collection of all OpenType glyph typefaces of this font family.
        /// </summary>
        public IReadOnlyCollection<string> GetGlyphTypefaceKeys()
        {
#if DEBUG
            foreach (var key in _glyphTypefaces.Keys)
                Debug.Assert(key.Count(ch => ch == '|') == 2);
#endif
            return new ReadOnlyCollection<string>([.. _glyphTypefaces.Keys]);
        }
        /// <summary>
        /// Gets a read only collection of all OpenType glyph typefaces of this font family.
        /// </summary>
        public IReadOnlyCollection<OpenTypeGlyphTypeface> GetGlyphTypefaces()
        {
#if DEBUG
            foreach (var key in _glyphTypefaces.Keys)
                Debug.Assert(key.Count(ch => ch == '|') == 2);
#endif
            return new ReadOnlyCollection<OpenTypeGlyphTypeface>([.. _glyphTypefaces.Values]);
        }

        /// <summary>
        /// Tries to return a glyph typeface that fulfils the specified typeface features.
        /// Returns null if no soch glyph typeface exists.
        /// </summary>
        public OpenTypeGlyphTypeface? ResolveTypeface(OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch)
        {
            var key = OtKeyHelper.ComputeTypefaceStyleKey(fontStyle, fontWeight, fontStretch);
            var font = _glyphTypefaces.GetValueOrDefault(key);
            return font;
        }

        // No, we allow only perfect matches or fail otherwise.
        //public OpenTypeGlyphTypeface? ResolveTypeface(OpenTypeTypeface typeface)
        //{
        //    // TODO: Under Construction
        //    var all = _glyphTypefaces.Values;
        //    OpenTypeGlyphTypeface? bestWeight = null;
        //    foreach (var t in all)
        //    {
        //        if (t.FontDescriptor.FontWeight == typeface.Weight)
        //        {
        //            if (bestWeight == null)
        //            {
        //                bestWeight = t;
        //            }
        //        }
        //    }
        //    return null;

        //    //var key = OtKeyHelper.ComputeTypefaceStyleKey(style, weight, stretch, false, false);
        //    //var font = _glyphTypefaces.GetValueOrDefault(key);
        //    //return font;
        //}

        /// <summary>
        /// Gets the glyph typeface whose underlying font is used for getting the family specific attributes.
        /// </summary>
        /// <value>
        /// The reference glyph typeface.
        /// </value>
        /// <exception cref="System.InvalidOperationException">An empty font family has no ReferenceFontFace.</exception>
        public OpenTypeGlyphTypeface ReferenceGlyphTypeface
        {
            get
            {
                const string normalKey = "N|400|5";
                const string boldKey = "N|700|5";
                const string italicKey = "I|400|5";

                if (_referenceGlyphTypeface == null)
                {
                    if (_glyphTypefaces.Count == 0)
                        throw new InvalidOperationException("An empty font family has no ReferenceFontFace.");

                    var glyphTypeface = _glyphTypefaces.GetValueOrDefault(normalKey)
                                        ?? _glyphTypefaces.GetValueOrDefault(boldKey)
                                        ?? _glyphTypefaces.GetValueOrDefault(italicKey);
                    _referenceGlyphTypeface = glyphTypeface != null
                        ? glyphTypeface
                        // HACK: Just return first font.
                        : _glyphTypefaces.Values.First();
                }
                return _referenceGlyphTypeface;
            }
        }

        /// <summary>
        /// Gets the name of the font family.
        /// </summary>
        public string FamilyName
        {
            get
            {
                // If a family was created empty the family name may be spelled inconsistently,
                // e.g. ‘Courier new’ instead of ‘Courier New’. Therefore, if at least one
                // glyph typeface is in the family, we adjust the family name with the value
                // from the OpenType font.
                if (!_nameAdjusted)
                {
                    if (_glyphTypefaces.Count > 0)
                    {
                        field = ReferenceGlyphTypeface.FamilyName;
                        _nameAdjusted = true;
                    }
                }
                return field;
            }
        }
        bool _nameAdjusted;

        /// <summary>
        /// Gets from name.
        /// </summary>
        public static OpenTypeFontFamily? GetFromName(string familyName)
        {
            var openTypeFontFamilyCache = OtGlobals.Global.OTFonts.OTFontFamilyCache;
            if (openTypeFontFamilyCache.TryGetFontFamily(familyName, out var otFontFamily))
                return otFontFamily;
            return null;
        }

        //public static OpenTypeFontFamily GetOrCreateFontFamily(OpenTypeGlyphTypeface glyphTypeface)
        //{
        //    var openTypeFontFamilyCache = OtGlobals.Global.OTFonts.OTFontFamilyCache;

        //    var fontFamily = openTypeFontFamilyCache.AddToFontFamily(glyphTypeface);

        //    return fontFamily;
        //}

        /// <summary>
        /// Gets or creates font family based on its name.
        /// If the font family is created it contains no glyph typeface.
        /// </summary>
        public static OpenTypeFontFamily GetOrCreateFontFamily(string familyName)
        {
            var openTypeFontFamilyCache = OtGlobals.Global.OTFonts.OTFontFamilyCache;

            var otFontFamily = openTypeFontFamilyCache.GetOrAddFontFamily(familyName);

            //if (referenceFont != null)
            //    otFontFamily.TryAddGlyphTypeface(referenceFont.GetCanonicalGlyphTypeface());

            return otFontFamily;
        }

        OpenTypeGlyphTypeface? _referenceGlyphTypeface;

        // Maps style key to glyph typefaces.
        // An OpenTypeFontFamily is composed of OpenTypeGlyphTypeface objects (not of OpenTypeTypeface objects)
        // because of style simulation.
        readonly ConcurrentDictionary<string, OpenTypeGlyphTypeface> _glyphTypefaces = new(StringComparer.OrdinalIgnoreCase);
    }
}
