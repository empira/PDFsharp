// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

#pragma warning disable 0649

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Represents an OpenType glyph typeface.
    /// An OpenTypeGlyphTypeface holds an OpenTypeFont plus style simulations flags. It can hold 
    /// adjusted values for family name, face name, font style, font weight, and font stretch.
    /// Because of the style simulations there can be up to four OpenTypeGlyphTypeface for one OpenTypeFont.
    /// </summary>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]  // TODO
    public sealed class OpenTypeGlyphTypeface
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenTypeGlyphTypeface"/> class from the URI
        /// of a font file. The instance is not added to the cache and has only an OpenType font family
        /// that contains this instance.
        /// </summary>
        /// <param name="fontUri">The font URI.</param>
        /// <param name="styleSimulations">The style simulations.</param>
        /// <exception cref="System.ArgumentException"></exception>
        /// <exception cref="System.IO.FileNotFoundException"></exception>
        public OpenTypeGlyphTypeface(Uri fontUri, OpenTypeStyleSimulations styleSimulations = OpenTypeStyleSimulations.None)
        {
#if DEBUG
            InstanceNumber = ++_instanceCounter;
#endif
            if (!fontUri.IsFile)
                throw new ArgumentException(GfxMsgs.Font_NoFileUri(fontUri).Message);

            // _fontUri = fontFaceUri;  TODO???
            var fontSource = OpenTypeFontSource.GetOrCreateFrom(fontUri);
            if (fontSource == null)
                throw new FileNotFoundException();

            Font = fontSource.OTFont;
            StyleSimulations = styleSimulations;

            var fd = FontDescriptor;
            (GTfKey, TfKey, StyleKey) = OtKeyHelper.ComputeKeys(fd.FamilyName,
                fd.FontStyle, fd.FontWeight, fd.FontStretch, styleSimulations);

            Initialize();
        }

        public OpenTypeGlyphTypeface(OpenTypeFont otFont,
            OpenTypeStyleSimulations styleSimulations = OpenTypeStyleSimulations.None, string? key = null)
        {
#if DEBUG
            InstanceNumber = ++_instanceCounter;
#endif
            Font = otFont;
            StyleSimulations = styleSimulations;

            var fd = otFont.FontDescriptor;
            (GTfKey, TfKey, StyleKey) = OtKeyHelper.ComputeKeys(fd.FamilyName,
                fd.FontStyle, fd.FontWeight, fd.FontStretch,
                styleSimulations);

            Initialize();
        }

        public OpenTypeGlyphTypeface(string familyName, string? faceName,
            OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch,
            OpenTypeStyleSimulations styleSimulations, OpenTypeFont basedOnFont)
        {
#if DEBUG
            InstanceNumber = ++_instanceCounter;
#endif
            Font = basedOnFont;
            StyleSimulations = styleSimulations;
            (GTfKey, TfKey, StyleKey) = OtKeyHelper.ComputeKeys(familyName, fontStyle, fontWeight, fontStretch, styleSimulations);

            // Use font descriptor in the first place and then…
            Initialize();

            // … override with alternate values.
            // But do not override names from an OpenType font if they only differ in case.
            if (String.Compare(FamilyName, familyName, StringComparison.OrdinalIgnoreCase) != 0)
                FamilyName = familyName;

            faceName ??= OtNameHelper.ComputeFaceName(fontStyle, fontWeight, fontStretch);
            if (String.Compare(FaceName, faceName, StringComparison.OrdinalIgnoreCase) != 0)
                FaceName = faceName;

            Style = fontStyle;
            Weight = fontWeight;
            Stretch = fontStretch;
        }

        void Initialize()
        {
            var fd = FontDescriptor;
            float upm = fd.UnitsPerEm;

            FamilyName = fd.FamilyName;
            FaceName = fd.SubfamilyName;
            GlyphCount = fd.GlyphCount;
            Style = fd.FontStyle;
            Weight = fd.FontWeight;
            Stretch = fd.FontStretch;
            Height = fd.Height / upm;
            Baseline = fd.Baseline / upm;
            CapsHeight = fd.CapHeight / upm;
            XHeight = fd.XHeight / upm;
            Symbol = fd.IsSymbolFont;
            UnderlinePosition = fd.UnderlinePosition / upm;
            UnderlineThickness = fd.UnderlineThickness / upm;
            StrikethroughPosition = fd.StrikeoutPosition / upm;
            StrikethroughThickness = fd.StrikeoutSize / upm;
        }

        public static OpenTypeGlyphTypeface GetOrCreate(OpenTypeFont font, OpenTypeStyleSimulations styleSimulations)
        {
            var otDescriptor = font.FontDescriptor;

            var key = OtKeyHelper.ComputeGlyphTypefaceKey(otDescriptor.FamilyName,
                otDescriptor.FontStyle, otDescriptor.FontWeight, otDescriptor.FontStretch,
                styleSimulations);

            var openTypeGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            if (!openTypeGlyphTypefaceCache.TryGetGlyphTypeface(key, out var otGlyphTypeface))
            {
                otGlyphTypeface = new(font, styleSimulations, key);
                openTypeGlyphTypefaceCache.TryAddGlyphTypeface(otGlyphTypeface);
            }
            return otGlyphTypeface;
        }

        public static OpenTypeGlyphTypeface GetOrCreate(OpenTypeFontSource fontSource, OpenTypeStyleSimulations styleSimulations)
        {
            var font = fontSource.OTFont;
            var fd = font.FontDescriptor;

            var key = OtKeyHelper.ComputeGlyphTypefaceKey(fd.FamilyName,
                fd.FontStyle, fd.FontWeight, fd.FontStretch, styleSimulations);

            var openTypeGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            if (!openTypeGlyphTypefaceCache.TryGetGlyphTypeface(key, out var otGlyphTypeface))
            {
                otGlyphTypeface = new(font, styleSimulations, key);
                openTypeGlyphTypefaceCache.TryAddGlyphTypeface(otGlyphTypeface);
            }
            return otGlyphTypeface;
        }

        public static OpenTypeGlyphTypeface GetOrCreate(string familyName,
            OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch,
            OpenTypeFontSource fontSource, OpenTypeStyleSimulations styleSimulations)
        {
            var font = fontSource.OTFont;
            var fd = font.FontDescriptor;

            var key = OtKeyHelper.ComputeGlyphTypefaceKey(familyName,
                fontStyle, fontWeight, fontStretch, styleSimulations);

            var otGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;
            if (!otGlyphTypefaceCache.TryGetGlyphTypeface(key, out var glyphTypeface))
            {
                glyphTypeface = new(familyName, null,
                    fontStyle, fontWeight, fontStretch,
                    styleSimulations, font);
                otGlyphTypefaceCache.TryAddGlyphTypeface(glyphTypeface);
            }
            return glyphTypeface;
        }

        /// <summary>
        /// Adds to caches.
        /// </summary>
        public bool AddToCaches()
        {
            var openTypeFontFamilyCache = OtGlobals.Global.OTFonts.OTFontFamilyCache;
            var otGlyphTypefaceCache = OtGlobals.Global.OTFonts.OTGlyphTypefaceCache;

            var fontFamily = openTypeFontFamilyCache.GetOrAddFontFamily(FamilyName);
            // Override dummy family entry if one exists.
            FontFamily = fontFamily;
            bool success1 = otGlyphTypefaceCache.TryAddGlyphTypeface(this);
            bool success2 = fontFamily.TryAddGlyphTypeface(this);
            return success1 && success2;
        }

        /// <summary>
        /// Gets the glyph typeface key of this glyph typeface.
        /// </summary>
        public string GTfKey { get; private set; }

        public string TfKey { get; private set; }

        public string StyleKey { get; private set; }

        /// <summary>
        /// Gets the underlying font.
        /// </summary>
        public OpenTypeFont Font { get; init; }

        /// <summary>
        /// Gets the underlying font descriptor.
        /// </summary>
        public OpenTypeFontDescriptor FontDescriptor => Font.FontDescriptor;

        public OpenTypeFontFamily FontFamily
        {
            get
            {
                // Create a dummy family with only this gtf if none exists.
                field ??= new(FamilyName, this);
                return field;
            }
            private set;
        }

        // ------- From PdfSharp.Graphics.Media.Implementation.PdfFontFaceImplementation

        public string FamilyName { get; private set; } = null!;

        public string FaceName { get; private set; } = null!;

        public int GlyphCount { get; private set; }

        public byte[] ComputeSubset(ICollection<ushort> glyphs) => throw new NotImplementedException(); // TODO

        public Stream GetFontStream() => throw new NotImplementedException(); // TODO

        public OpenTypeFontStyle Style { get; private set; }

        public OpenTypeFontWeight Weight { get; private set; }

        public OpenTypeFontStretch Stretch { get; private set; }

        public float Height { get; private set; }

        public float Baseline { get; private set; }

        public float CapsHeight { get; private set; }

        public float XHeight { get; private set; }

        public bool Symbol { get; private set; }

        public float UnderlinePosition { get; private set; }

        public float UnderlineThickness { get; private set; }

        public float StrikethroughPosition { get; private set; }

        public float StrikethroughThickness { get; private set; }

        // TODO Copy from PdfSharp.Graphics.Media.Implementation.PdfFontFaceImplementation

        //IDictionary<ushort, float> AdvanceWidths { get; }

        //IDictionary<ushort, float> AdvanceHeights { get; }

        //IDictionary<ushort, float> LeftSideBearings { get; }

        //IDictionary<ushort, float> RightSideBearings { get; }

        //IDictionary<ushort, float> TopSideBearings { get; }

        //IDictionary<ushort, float> BottomSideBearings { get; }

        //IDictionary<ushort, float> DistancesFromHorizontalBaselineToBlackBoxBottom { get; }

        //IDictionary<int, ushort> CharacterToGlyphMap { get; }

        public OpenTypeStyleSimulations StyleSimulations { get; }

        // -------

        /// <summary>
        /// Gets a value indicating whether this glyph typeface uses bold simulation.
        /// </summary>
        public bool IsBoldSimulated => (StyleSimulations & OpenTypeStyleSimulations.BoldSimulation) != 0;

        /// <summary>
        /// Gets a value indicating whether this glyph typeface uses italic simulation.
        /// </summary>
        public bool IsItalicSimulated => (StyleSimulations & OpenTypeStyleSimulations.ItalicSimulation) != 0;

        internal string DebuggerDisplay =>
#if DEBUG
            Invariant($"OpenTypeGlyphTypeface: '{FamilyName}·{FaceName}' OT:'{FontDescriptor.FamilyName}·{FontDescriptor.SubfamilyName}' id={Font.FontSource.InstanceNumber:00}");
#else
            Invariant($"OpenTypeGlyphTypeface: '{FamilyName}·{FaceName}' OT:'{FontDescriptor.FamilyName}·{FontDescriptor.SubfamilyName}' id={-1:00}");
#endif

#if DEBUG
        /// <summary>
        /// The unique instance number used for debugging font management.
        /// </summary>
        internal readonly int InstanceNumber;

        static int _instanceCounter;
#endif
    }
}
