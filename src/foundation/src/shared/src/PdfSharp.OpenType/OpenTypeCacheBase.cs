// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

// v7.0 Ready

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Some helper functions for formating cache dumps.
    /// </summary>
    public class OpenTypeCacheBase
    {
        protected const int TfKeyLength = 28;

        protected const int FaceNameLength = 30 + 23;

        protected static string FormatChecksum(ulong checksum) => $"»{checksum % 99991:D6}«";

        protected static string FormatKey(string key) => $"»{key}«";

        protected static string FormatNames(OpenTypeFont font)
            => $"“{font.FontDescriptor.FamilyName}·{font.FontDescriptor.SubfamilyName}”";

        protected static string FormatNames(OpenTypeFontDescriptor fontDescriptor)
            => $"“{fontDescriptor.FamilyName}·{fontDescriptor.SubfamilyName}”";

        protected static string FormatFamFaceName(OpenTypeFontDescriptor fontDescriptor)
            => $"“{fontDescriptor.FamilyName}·{fontDescriptor.SubfamilyName}”";

        protected static string FormatOtFamFaceName(OpenTypeFontDescriptor fontDescriptor)
            => $"“{fontDescriptor.FamilyName}·{fontDescriptor.SubfamilyName}”";

        protected static string FormatNames(OpenTypeGlyphTypeface typeface)
            => $"“{typeface.FamilyName}·{typeface.FaceName}”";

        protected static string FormatFontSource(OpenTypeFontSource fontSource)
#if DEBUG
            => $" {fontSource.OTFont.GlyphCount,-4}    {fontSource.InstanceNumber:00}";
#else
            => $" {fontSource.OTFont.GlyphCount,-4}    {-1:00}";
#endif

        protected static string FormatGlyphTypeface(OpenTypeGlyphTypeface glyphTypeface)
#if DEBUG
            => $" {glyphTypeface.InstanceNumber:00}     {glyphTypeface.Font.FontSource.InstanceNumber:00}";
#else
            => $" {-1:00}     {-1:00}";
#endif
    }
}