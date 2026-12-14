// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

//#define TEST_DIGITS

using FluentAssertions;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using MigraDoc.RtfRendering;
using PdfSharp.Charting;
using PdfSharp.Internal.Imaging.Png.BigGustave;
using PdfSharp.Internal.OpenType;
using PdfSharp.Logging;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Signatures;
using PdfSharp.Quality;
using PdfSharp.Quality.Build;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Xunit;

namespace MigraDoc.Tests.Build
{
    [Collection("PDFsharp")]
    public class ReleaseBuildTests // CHECK_BEFORE_RELEASE Run before release.
    {

        /// <summary>
        /// Check for classes or functions ending with underscore or underscore plus digit.
        /// Note: Identifiers with trailing underscore plus digit will only show if there is only one underscore.
        /// Otherwise, many compiler-generated identifiers would be shown in the list.
        /// </summary>
        [Fact]
        public static void Check_renamed_classes_or_functions()
        {
            // Check to undo some temporary renames.

            var rbu = new ReleaseBuildUtility();

            // ===== Get assemblies to be tested.

            // PDFsharp
            // PdfSharp.dll
            var pdfSharpAssembly = typeof(PdfDocument).Assembly;
            // PdfSharp.Charting.dll
            var pdfSharpChartingAssembly = typeof(Chart).Assembly;
            // PdfSharp.Cryptography.dll
            var pdfSharpCryptographyAssembly = typeof(PdfSharpDefaultSigner).Assembly;
            // PdfSharp.BuildConfig.dll => skipped.
            // PdfSharp.Fonts.dll => skipped.
            // PdfSharp.Imaging.dll
            var pdfSharpImagingAssembly = typeof(Png).Assembly;
            // PdfSharp.OpenType.dll
            var pdfSharpOpenTypeAssembly = typeof(OpenTypeFontDescriptor).Assembly;
            // PdfSharp.Quality.dll
            var pdfSharpQualityAssembly = typeof(IOUtility).Assembly;
            // PdfSharp.System.dll
            var pdfSharpSystemAssembly = typeof(LogHost).Assembly;
            // PdfSharp.TestHelper.dll => skipped.
            // PdfSharp.Testing.dll => skipped.
            // PdfSharp.WPFonts.dll => skipped.

            // ----- Process the assemblies.
            rbu.AddAssembly(pdfSharpAssembly, pdfSharpChartingAssembly, pdfSharpCryptographyAssembly,
                pdfSharpImagingAssembly, pdfSharpOpenTypeAssembly, pdfSharpQualityAssembly, pdfSharpSystemAssembly);

            // ===== Get assemblies to be tested.

            // MigraDoc
            // MigraDoc.DocumentObjectModel.dll
            var migraDocDomAssembly = typeof(Document).Assembly;
            // MigraDoc.Rendering.dll
            var migraDocRenderingAssembly = typeof(DocumentRenderer).Assembly;
            // MigraDoc.RtfRendering.dll
            var migraDocRtfRenderingAssembly = typeof(RtfDocumentRenderer).Assembly;

            // ----- Process the assemblies.
            rbu.AddAssembly(migraDocDomAssembly, migraDocRenderingAssembly, migraDocRtfRenderingAssembly);

            var messages = rbu.Messages; // One string per identifier.
            var message = String.Join("\r\n", messages); // All results joined in one string for easy inspection.
            messages.Length.Should().Be(0, "no identifiers ending with underscore or underscore plus digit should be found");
        }
    }
}
