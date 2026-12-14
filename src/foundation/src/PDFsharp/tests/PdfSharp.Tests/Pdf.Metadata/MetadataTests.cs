// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using Org.BouncyCastle.Utilities;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Metadata;
using PdfSharp.Quality;
using Xunit;

namespace PdfSharp.Tests.Pdf.Metadata
{
    [Collection("PDFsharp")]
    public class MetadataTests : IDisposable
    {
        readonly string _tempRoot = PdfFileUtility.GetUnitTestPath(typeof(MetadataTests));

        public MetadataTests()
        { }

        public void Dispose()
        { }

        [Fact]
        public void Test_Catalog_entries()
        {
            var src = @"C:\Users\StLa\Desktop\PDFsharp\PDF-References/pdfreference1.7.pdf";
            //var src = "d:/pdfreference1.7.pdf";
            var dest = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + "PdfReference1.7.pdf");
            if (!File.Exists(src))
                return;

            //var doc = PdfReader.Open(file, "User", PdfDocumentOpenMode.Import);
            var doc = PdfReader.Open(src, PdfDocumentOpenMode.Modify);
            var mdManager = MetadataManager.ForDocument(doc);
            //var metadata = mdManager.Metadata;

            var metadata = doc.Catalog.GetOrCreateMetadata();

            var xml = metadata.ToString();
            xml = xml[..17] + "UTF8" + xml[21..];
            // XMP metadata will be used only if ModDate of document info is not newer than XMP. Manipulate XMP date to make it newer.
            xml = xml.Replace("<xap:MetadataDate>2006-11-09T14:01:16-03:30</xap:MetadataDate>", $"<xap:MetadataDate>{DateTime.Now.Year:4}-12-31T14:01:16-03:30</xap:MetadataDate>");
            // Modify title in XMP to show that XMP is used for display.
            xml = xml.Replace("<rdf:li xml:lang=\"x-default\">PDF Reference, version 1.7</rdf:li>", "<rdf:li xml:lang=\"x-default\">PDF Reference, version 1.7 (modified)</rdf:li>");
            metadata.SetMetadata(xml);

            doc.Options.Layout = PdfWriterLayout.Verbose;
            doc.Save(dest);
        }

        [Theory]
        [InlineData(MetadataEncodingType.UTF8)]
        //[InlineData(MetadataEncodingType.UTF16LE)]  // Creates an invalid PDF file that is accepted by Acrobat.
        //[InlineData(MetadataEncodingType.UTF16BE)]  // Creates an invalid PDF file that is accepted by Acrobat.
        //[InlineData(MetadataEncodingType.UTF32LE)]  // Creates an invalid PDF file that is not accepted by Acrobat.
        //[InlineData(MetadataEncodingType.UTF32BE)]  // Creates an invalid PDF file that is not accepted by Acrobat.
        void ReadWrite_AutoCreate_metadata(MetadataEncodingType type)
        {
            var doc = new PdfDocument();
            doc.AddPage();
            SetSomeMetadata(doc);

            var mdManager = MetadataManager.ForDocument(doc);
            var metadata = doc.Catalog.GetOrCreateMetadata()!;

            var xml = metadata.ToString();
            xml.Should().BeEmpty();

            xml = metadata.CreateDefaultMetadata(type);
            metadata.SetMetadata(xml);
            xml = metadata.ToString();
            xml.Should().NotBeEmpty();

            var dest = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(ReadWrite_AutoCreate_metadata) + $"-with-{type}");
            doc.Options.Layout = PdfWriterLayout.Compact;
            doc.Save(dest);

            var doc2 = PdfReader.Open(dest);
            var xml2 = doc2.Catalog.GetOrCreateMetadata().ToString();
            // ReSharper disable StringLiteralTypo
            xml2.Should().StartWith($"""<?xpacket begin="{type}" id="W5M0MpCehiHzreSzNTczkc9d"?>""");
            // ReSharper restore StringLiteralTypo
        }

        void SetSomeMetadata(PdfDocument doc)
        {
            var info = doc.Info;

            info.Title = "Test document (Title) おはよう സുപ്രഭാതം";
            info.Author = "Stefan Lange (Author)";
            info.Subject = "Test XMP metadata (Subject)";
            info.Keywords = "Some Keywords (Keywords)";
            info.Creator = "PDFsharp (Creator)";
            info.Elements.SetString(PdfDocumentInformation.Keys.Producer, "MigraDoc (Producer)");
#if true_
            info.Title = "TTTT";
            info.Author = "AAAA";
            info.Subject = "SSSS";
            info.Keywords = "KKKK";
            info.Creator = "CCCC";
#endif
        }

        [Fact]
        public void Write_and_read_simple_metadata()
        {
            const string title = "Created with PDFsharp & MigraDoc <c> empira Software GmbH";
            const string author = "PDFsharp team & Co.";
            const string subject = "Das Einlesen der Metadaten führt zu einem „Déjà-vu“";
            const string keywords = "PDFsharp & MigraDoc; <c> empira Software GmbH";

            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

            // Create a new PDF document.
            var document = new PdfDocument();
            document.ViewerPreferences.FitWindow = true;
            document.Info.Title = title;
            document.Info.Author = author;
            document.Info.Subject = subject;
            document.Info.Keywords = keywords;
            var mm = MetadataManager.ForDocument(document);
            mm.Strategy = DocumentMetadataStrategy.AutoGenerate;

            // Create an empty page in this document.
            var page = document.AddPage();

            // Save the document…
            var ms1 = new MemoryStream();
            document.Save(ms1);

            var doc = PdfEncoders.RawEncoding.GetString(ms1.GetBuffer(), 0, (int)ms1.Length);

#if true_
            // Use this code if you want to inspect the file.
            var dest = PdfFileUtility.GetTempPdfFullFileName(_tempRoot + nameof(Write_and_read_simple_metadata));
            using (var fs = File.Open(dest!, FileMode.Create))
            {
                fs.Write(ms1.GetBuffer(), 0, (int)ms1.Length);
            }
#endif

            // The literals should be HTML-encoded in XMP, so there should be only one unencoded instance.
            // Title is different because in Debug build, it also occurs in the file header.
            var ind1 = doc.IndexOf(title, StringComparison.Ordinal);
            var ind2 = doc.LastIndexOf(title, StringComparison.Ordinal);
            var tInd1 = doc.IndexOf("<dc:title>", StringComparison.Ordinal);
            var tInd2 = doc.LastIndexOf("<dc:title>", StringComparison.Ordinal);
            ind1.Should().BeGreaterThan(0);
#if DEBUG
            // Debug: there should be two occurences of the unmodified title, but before the XMP block.
            ind1.Should().BeLessThan(ind2);
            ind2.Should().BeLessThan(tInd2);
            tInd1.Should().Be(tInd2);
#else
            // Release: there should only be one occurence of the unmodified title.
            ind1.Should().Be(ind2);
#endif
            ind2.Should().BeLessThan(tInd2);
            tInd1.Should().Be(tInd2);
            ind1 = doc.IndexOf(author, StringComparison.Ordinal);
            ind2 = doc.LastIndexOf(author, StringComparison.Ordinal);
            ind1.Should().BeGreaterThan(0);
            ind1.Should().Be(ind2);
            ind1 = doc.IndexOf(subject, StringComparison.Ordinal);
            ind2 = doc.LastIndexOf(subject, StringComparison.Ordinal);
            ind1.Should().Be(-1); // Subject contains special characters and is hex encoded.
            ind1.Should().Be(ind2);
            ind1 = doc.IndexOf(keywords, StringComparison.Ordinal);
            ind2 = doc.LastIndexOf(keywords, StringComparison.Ordinal);
            ind1.Should().BeGreaterThan(0);
            ind1.Should().Be(ind2);

            ind1 = doc.IndexOf("PDFsharp &amp; MigraDoc", StringComparison.Ordinal);
            ind1.Should().BeGreaterThan(0);

            // PDFsharp should be able to read the file just written.
            var doc2 = PdfReader.Open(ms1);
            doc2.Info.Title.Should().Be(title);
            doc2.Info.Author.Should().Be(author);
            doc2.Info.Subject.Should().Be(subject);
            doc2.Info.Keywords.Should().Be(keywords);
        }
    }
}
