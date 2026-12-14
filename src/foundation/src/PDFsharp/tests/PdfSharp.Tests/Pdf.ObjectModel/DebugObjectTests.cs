// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Internal;
using PdfSharp.Quality;
using System.Text.RegularExpressions;
using Xunit;

namespace PdfSharp.Tests.Pdf.ObjectModel
{
    [Collection("PDFsharp")]
    public class DebugObjectTests : ObjectModelTestsBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(DebugObjectTests));

        [Fact]
        public void Test_empty_dictionary()
        {
            var doc = new PdfDocument();
            doc.AddPage();
            var catalog = doc.Catalog;

            var dict1 = new PdfDebugDictionary();
            dict1.Elements.Add("/45", new PdfInteger(45));
            catalog.Elements.Add("/debugdict1", dict1);

            var dict2 = new PdfDebugDictionary();
            dict2.Elements.Add("/46", new PdfInteger(6));
            doc.Internals.AddObject(dict2);
            catalog.Elements.Add("/debugdict2", dict2);

            string filename = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_empty_dictionary));
            doc.Save(filename);
            PdfFileUtility.ShowDocumentIfDebugging(filename);
        }

        [Fact]
        public void Test_empty_dictionary_with_stream()
        {
            var doc = new PdfDocument();
            doc.AddPage();
            var catalog = doc.Catalog;

            //var dict1 = new PdfDebugDictionary();
            //dict1.Elements.Add("/45", new PdfInteger(45));
            //catalog.Elements.Add("/debugdict1", dict1);

            var dict2 = new PdfDebugDictionary();
            dict2.Elements.Add("/46", new PdfInteger(6));
            doc.Internals.AddObject(dict2);
            catalog.Elements.Add("/debugdict2", dict2);
            dict2.Stream = new("This is a test"u8.ToArray(), dict2);
            dict2.StreamLength = -42;

            string filename = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_empty_dictionary_with_stream));
            doc.Save(filename);
            PdfFileUtility.ShowDocumentIfDebugging(filename);
        }

        [Fact]
        public void Test_empty_dictionary_with_literal_stream()
        {
            var doc = new PdfDocument();
            doc.AddPage();
            var catalog = doc.Catalog;

            //var dict1 = new PdfDebugDictionary();
            //dict1.Elements.Add("/45", new PdfInteger(45));
            //catalog.Elements.Add("/debugdict1", dict1);

            var dict2 = new PdfDebugDictionary();
            dict2.Elements.Add("/46", new PdfInteger(6));
            doc.Internals.AddObject(dict2);
            catalog.Elements.Add("/debugdict2", dict2);
            dict2.LiteralStreamContent = """
                >>
                stream
                some stream content
                endstream
                """.UseSpecificNewLine("\n");
            dict2.StreamLength = -472;

            string filename = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Test_empty_dictionary_with_stream));
            doc.Save(filename);
            PdfFileUtility.ShowDocumentIfDebugging(filename);
        }
    }

    static class ReplaceCrLfWithLf
    {
        public static string UseSpecificNewLine(this string value, string specificNewline) => Regex.Replace(value, @"(\r\n|\r|\n)", specificNewline);
    }
}
