// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Diagnostics;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Quality;
using Xunit;
using FluentAssertions;

// Internal stuff, do not delete.

namespace PdfSharp.Tests.Pdf
{
    [Collection("PDFsharp")]
    public class PrimitiveObjects : IDisposable
    {
        readonly string _tempRoot = "unit-tests/" + typeof(PrimitiveObjects).Namespace + "/";

        public PrimitiveObjects()
        {
            PdfSharpCore.ResetAll();
#if CORE
            GlobalFontSettings.FontResolver = new UnitTestFontResolver();
#endif
        }

        public void Dispose()
        {
            PdfSharpCore.ResetAll();
        }

        //[Fact]
        public void Read_PDF_with_flattened_primitives()
        {
            // Flatten is default for reading PDF files.
            //PdfItem x;
            //var rot = Primitives.AsInteger(rotate);
            //var rot2 = ((IPdfValue)rotate).AsInteger(rotate);
            //rotate.TryGetAsInteger()
        }
    }

    class Primitives
    {
        IReadOnlyCollection<PdfPrimitiveObject> GetPrimitiveObjects() => null!;

        static bool AsBool(bool defaultValue = false) => false;

        static int AsInteger(int defaultValue = 0) => 0;

        static long AsLongInteger(long defaultValue = 0) => 0;

        static double AsReal(double defaultValue = 0) => 0;

        static string AsString(string defaultValue = "") => "";

        static DateTimeOffset AsDateTimeOffset(DateTimeOffset defaultValue = new DateTimeOffset()) => default;

        static Name AsName(Name defaultValue = default) => default;
    }
}
