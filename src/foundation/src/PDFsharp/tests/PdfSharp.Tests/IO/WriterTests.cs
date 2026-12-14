// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Quality;
using PdfSharp.Snippets.Font;
using PdfSharp.TestHelper;
using System.Xml.Linq;
using PdfSharp.Pdf.Advanced;
using Xunit;
using static PdfSharp.Pdf.PdfPage;

namespace PdfSharp.Tests.IO
{
    [Collection("PDFsharp")]
    public class WriterTests
    {

#if true
        [Fact]
        public void Test_issues()
        {
            var document = CreateDocument("CompactLayout-IssuesXXX");
            document.Options.Layout = PdfWriterLayout.Compact;

            var catalog = document.Catalog;

            var dict = new PdfDictionary(document/*, true*/);
            document.Internals.AddObject(dict);
            var bytes = PdfEncoders.RawEncoding.GetBytes("ABC");
            dict.CreateStream(bytes);

            catalog.Elements.Add("/TestStream", dict);

            Save(document);
        }
        protected PdfDocument CreateDocument(string name)
        {
            var _document = PdfDocUtility.CreateNewPdfDocument(name);
            _document.Info.Title = name;
            var _page = _document.AddPage();

            return _document;
        }
        protected string Save(PdfDocument document, string? filename = null)
        {
            filename ??= document.Info.Title;
            var _fullFilename = PdfFileUtility.GetTempPdfFullFileName("Pdf-ObjectModel/" + filename);
            //Document.Options.Layout = PdfWriterLayout.Compact;
            document.Save(_fullFilename);
            return _fullFilename;
        }
#endif

        [Fact]
        public void Test_ObjectReferences()
        {
            var _document = PdfDocUtility.CreateNewPdfDocument("ObjectReferences");
            _document.Info.Title = ((DocTag)_document.Tag!).Title;
            var _page = _document.AddPage();
            //document.Options.Layout = PdfWriterLayout.Compact;

            var catalog = _document.Catalog;
            var _100 = new PdfIntegerObject(_document, 100);
            var _0 = new PdfIntegerObject(_document, 0);
            _document.Internals.AddObject(_100);
            _document.Internals.AddObject(_0);

            var mediaBox = new PdfArray(_document);
            mediaBox.Elements.Add(new PdfInteger(0));
            mediaBox.Elements.Add(new PdfInteger(0));
            mediaBox.Elements.Add(PdfInternals.GetReference(_100)!);
            mediaBox.Elements.Add(new PdfInteger(100));
            _page.Elements.SetObject(InheritablePageKeys.MediaBox, mediaBox);

            _page.Elements.SetReference(InheritablePageKeys.Rotate, PdfInternals.GetReference(_0)!);

            var filename = _document.Info.Title;
            var _fullFilename = PdfFileUtility.GetTempPdfFullFileName("Pdf-ObjectModel/" + filename);
            _document.Save(_fullFilename);

            var text = File.ReadAllText(_fullFilename);
            // Simple test to get started.
            text.Should().Contain("/MediaBox[0 0 5 0 R 100]");
            text.Should().Contain("/Rotate 6 0 R");

            var input = PdfReader.Open(File.OpenRead(_fullFilename), PdfDocumentOpenMode.Import);
            var outDoc = new PdfDocument();
            outDoc.AddPage(input.Pages[0]);
            outDoc.Save(_fullFilename.Replace(".pdf", "_output.pdf"));
            // Check the file manually.
        }

        [Fact]
        public void Write_import_file()
        {
            var testFile = IOUtility.GetAssetsPath("archives/samples-1.5/PDFs/SomeLayout.pdf")!;

            var filename = PdfFileUtility.GetTempPdfFileName("ImportTest");

            var doc = PdfReader.Open(testFile, PdfDocumentOpenMode.Import);

            Action save = () => doc.Save(filename);
            save.Should().Throw<InvalidOperationException>();
        }
    }
}
