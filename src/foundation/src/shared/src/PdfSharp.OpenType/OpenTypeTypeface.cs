// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable IDE0044
#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Internal.OpenType
{
    // Used to select a type face.   
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public struct OpenTypeTypeface
    {
        public OpenTypeTypeface()
        { }

        public string FamilyName = "";

        public OpenTypeFontStyle FontStyle = OpenTypeFontStyle.Normal;

        public OpenTypeFontWeight FontWeight = OpenTypeFontWeight.Normal;

        public OpenTypeFontStretch FontStretch = OpenTypeFontStretch.Normal;

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        internal string DebuggerDisplay
            => Invariant($"OpenTypeTypeface: '{OtKeyHelper.ComputeTypefaceKey(FamilyName, FontStyle, FontWeight, FontStretch)}");
    }

    //enum WeightXxxx
    //{
    //    WildCard = 0,
    //    Exact = 1,
    //    LessThanOrEqual,
    //    GreaterOrEqual,
    //    Less,
    //    Greater
    //}
}
