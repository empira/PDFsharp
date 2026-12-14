// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Pdf.Annotations;
using PdfSharp.Quality;

namespace PdfSharp.Snippets
{
    public class Pangrams
    {
        public static string QuickBrownFox = "The quick brown fox jumps over the lazy dog. 1234567890 +-*/";
        public static string SphinxOfQuarz = "Sphinx of black quartz, judge my vow. 1234567890 +-*/";
        public static string TwelveBoxers = "Zwölf Boxkämpfer jagen Viktor quer über den großen Sylter Deich. 1234567890 +-*/";
    }

    public class LeftToRightText
    {
        /// <summary>
        /// A real Arabic pangram. In English, it translates to:
        /// “Wise text with a decisive secret and great significance, written on a green cloth and wrapped in blue leather.”
        /// </summary>
        public static string Arabic = "نص حكيم له سر قاطع وذو شأن عظيم مكتوب على ثوب أخضر ومغلف بجلد أزرق";

        /// <summary>
        /// Just kidding.
        /// </summary>
        public static string Arabic2 = "يقفز الثعلب البني السريع فوق الكسول. 1234567890 +-*/";
    }
}
