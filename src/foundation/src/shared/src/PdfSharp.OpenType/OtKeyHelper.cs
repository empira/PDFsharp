// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// The code that calculate all selection keys for font caching.
    /// </summary>
    public static class OtKeyHelper
    {
        // Note that the face name is no longer part of the key to find a font only from its family name
        // in combination with font style, width, and stretch. The face name cannot be known and therefore
        // cannot be part of the selection.

        public static string ComputeTypefaceKey(string familyName, OpenTypeFontStyle style, OpenTypeFontWeight weight, OpenTypeFontStretch stretch)
        {
            var key = Invariant($"{familyName}|{StyleKey(style)}|{(int)weight}|{(int)stretch}");
            return key;
        }

        public static string ComputeGlyphTypefaceKey(string familyName,
            OpenTypeFontStyle style, OpenTypeFontWeight weight, OpenTypeFontStretch stretch,
            OpenTypeStyleSimulations styleSimulations)
        {
            // A key with a ‘/’ has simulation flags and is a glyph typeface key.
            var key = Invariant($"{familyName}|{StyleKey(style)}|{(int)weight}|{(int)stretch}/{
                (((styleSimulations & OpenTypeStyleSimulations.BoldSimulation) != 0) ? 'B' : '-')}{(((styleSimulations & OpenTypeStyleSimulations.ItalicSimulation) != 0) ? 'I' : '-')}");
            return key;
        }

        /// <summary>
        /// Computes the glyph typeface key from font resolver.
        /// </summary>
        public static string ComputeGlyphTypefaceKey(string fontResolverFaceName,
            bool isBold, bool isItalic, bool isBoldSimulated, bool isObliqueSimulated)
        {
            return ComputeGlyphTypefaceKey(fontResolverFaceName,
                isItalic ? OpenTypeFontStyle.Italic : OpenTypeFontStyle.Normal,
                isBold ? OpenTypeFontWeight.Bold : OpenTypeFontWeight.Normal,
                OpenTypeFontStretch.Normal,
                (isBoldSimulated ? OpenTypeStyleSimulations.BoldSimulation : OpenTypeStyleSimulations.None) |
                (isObliqueSimulated ? OpenTypeStyleSimulations.ItalicSimulation : OpenTypeStyleSimulations.None));
        }

        /// <summary>
        /// Computes the glyph typeface key from font resolver.
        /// </summary>
        public static string ComputeGlyphTypefaceKey(string fontResolverFaceName,
            bool isBold, bool isItalic, OpenTypeStyleSimulations styleSimulations)
        {
            return ComputeGlyphTypefaceKey(fontResolverFaceName,
                isItalic ? OpenTypeFontStyle.Italic : OpenTypeFontStyle.Normal,
                isBold ? OpenTypeFontWeight.Bold : OpenTypeFontWeight.Normal,
                OpenTypeFontStretch.Normal,
                styleSimulations);
        }

        /// <summary>
        /// Like a glyph typeface key but without family name.
        /// </summary>
        public static string ComputeTypefaceStyleKey(
            OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch)
        {
            var key = Invariant($"{StyleKey(fontStyle)}|{(int)fontWeight}|{(int)fontStretch}");
            return key;
        }

        public static string ComputeStyleSimulationsKey(OpenTypeStyleSimulations styleSimulations)
        {
            var key = $"/{(((styleSimulations & OpenTypeStyleSimulations.BoldSimulation) != 0) ? 'B' : '-')}{(((styleSimulations & OpenTypeStyleSimulations.ItalicSimulation) != 0) ? 'I' : '-')}";
            return key;
        }

        public static (string gTfKey, string tfKey, string styleKey) ComputeKeys(string familyName,
            OpenTypeFontStyle fontStyle, OpenTypeFontWeight fontWeight, OpenTypeFontStretch fontStretch,
            OpenTypeStyleSimulations styleSimulations)
        {
            var styleKey = ComputeTypefaceStyleKey(fontStyle, fontWeight, fontStretch);
            var tfKey = $"{familyName}|{styleKey}";
            var gTfKey = $"{tfKey}{ComputeStyleSimulationsKey(styleSimulations)}";
            return (gTfKey, tfKey, styleKey);
        }

        /// <summary>
        /// Like a glyph typeface key but without family name.
        /// </summary>
        public static string ComputeTypefaceStyleKey(
            OpenTypeFontStyle style, OpenTypeFontWeight weight, OpenTypeFontStretch stretch,
            bool isBoldSimulated, bool isObliqueSimulated)
        {
            var key = Invariant($"{StyleKey(style)}|{(int)weight}|{(int)stretch}/{(isBoldSimulated ? 'B' : '-')}{(isObliqueSimulated ? 'I' : '-')}");
            return key;
        }

        static char StyleKey(OpenTypeFontStyle style)
            => (int)style switch { 0 => 'N', 1 => 'O', 2 => 'I', _ => throw new InvalidOperationException($"Invalid OpenType font style: {(int)style}") };

        public static string ComputeFontResolverInfoKey(string faceName,
            bool isBoldSimulated, bool isObliqueSimulated)
        {
            // A key with a ‘+’ is a font resolver info key.
            var key = Invariant($"{faceName}+{(isBoldSimulated ? "B" : '-')}{(isObliqueSimulated ? 'O' : '-')}");
            return key;
        }

        public static bool IsGlyphTypefaceKey(string key) => key.Contains('/');

        public static bool IsFontResolverInfoKey(string key) => key.Contains('+');
    }
}
