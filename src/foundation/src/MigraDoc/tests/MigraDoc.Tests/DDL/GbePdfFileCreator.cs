// MigraDoc - Creating Documents on the Fly
// See the LICENSE file in the solution root for more information.

using FluentAssertions;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.IO;
using MigraDoc.Rendering;
using PdfSharp.Diagnostics;
using PdfSharp.Fonts;
using PdfSharp.Pdf.Internal;
using PdfSharp.Quality;
using PdfSharp.Quality.Testing;
using System.Collections;
using System.Diagnostics;
using Xunit;
using static PdfSharp.Capabilities.Features;

namespace MigraDoc.Tests.DDL
{
    // We need the files only once, so run them in one framework only.
#if NET10_0
    [Collection("PDFsharp")]
    public class GbePdfFileCreator : PdfSharpTestBase
    {
        readonly string _tempRoot = GetTempRoot(typeof(GbePdfFileCreator));

        public GbePdfFileCreator()
        {
            PdfSharpCore.ResetAll();
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            //    var registry = new OpenTypeFontRegistry();
            //    WindowsFonts.RegisterArialTimesCourierWpfLike(ref registry);
            //    _gec.OTFontRegistry = registry;
        }

        [Fact]
        public void Create_GBE_PDF_reference_files()
        {
            var files = 0;
            var exceptions = 0;
            foreach (var file in new GbeFiles())
            {
                ++files;
                try
                {
                    CreatePdfFile(file);
                }
                catch (Exception)
                {
                    ++exceptions;
                }
            }

            files.Should().Be(34, "the count of traditional reference files");
            exceptions.Should().Be(0, "no exceptions should be thrown while rendering the reference files");
        }

        void CreatePdfFile(string name)
        {
            // IMPROVE May require changes for WSL/Linux/etc.
            var ddlFile = IOUtility.GetAssetsPath("archives/grammar-by-example/GBE/GBE-DDL/" + name);
            if (ddlFile is null)
                throw new InvalidOperationException($"DDL file {name} was  not found.");

            var folder = IOUtility.GetAssetsPath("temp/MigraDoc/GBE-reference-PDFs/")!;
            var path = folder + name.Replace(".mdddl", ".pdf", StringComparison.InvariantCultureIgnoreCase);
            if (path is null)
                throw new InvalidOperationException($"File {name} was  not found.");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var ansiEncoding = PdfEncoders.WinAnsiEncoding;

            Document document;
            DdlReader? reader = null;
            try
            {
                // The Grammar By Example files still have ANSI encoding.
                using var streamReader = new StreamReader(ddlFile, ansiEncoding);
                reader = new DdlReader(streamReader); //, _errorManager);
                document = reader.ReadDocument();
            }
            finally
            {
                reader?.Close();
            }

            // Create a renderer for PDF that uses Unicode font encoding.
            var pdfRenderer = new PdfDocumentRenderer();

            // Set the working directory so the renderer finds the referenced images.
            pdfRenderer.WorkingDirectory = Path.GetDirectoryName(ddlFile)!;

            CompatibilityPatch(document);

            // Set the MigraDoc document.
            pdfRenderer.Document = document;

            // Create the PDF document.
            pdfRenderer.RenderDocument();

            // Save the PDF document.
            pdfRenderer.Save(path);
        }

        void CompatibilityPatch(Document document)
        {
#if GDI || WPF
            var style = document.Styles[Style.DefaultParagraphName];
            // Verdana was the default style until about 2012 or so.
            // Since all reference documents created with PDFsharp 1.40 or earlier use Verdana, we change the default to Verdana here for all DLL snippets.
            Debug.Assert(style != null, nameof(style) + " != null");
            style!.Font.Name = "Verdana";
#endif
#if CORE
            // Core uses SnippetsFontResolver and all required fonts should be available.
            var style = document.Styles[Style.DefaultParagraphName];
            Debug.Assert(style != null, nameof(style) + " != null");
            // Since all reference documents created with PDFsharp 1.40 or earlier use Verdana, we change the default to Verdana here for all DLL snippets.
            style!.Font.Name = "Verdana";
#endif
        }
    }
#endif
}
