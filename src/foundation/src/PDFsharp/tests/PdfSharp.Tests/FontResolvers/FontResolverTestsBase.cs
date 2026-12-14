// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System;
using FluentAssertions;
using PdfSharp.Diagnostics;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Snippets.Font;
using Xunit;
using FontHelper = PdfSharp.Fonts.Internal.FontHelper;

namespace PdfSharp.Tests.FontResolvers
{
    public class FontResolverTestsBase : IDisposable
    {
        // Fonts from platform font resolver.
        //protected const string ArialName = "Arial";
        //protected const string TimesName = "Times New Roman";
        //protected const string CourierName = "Courier New";
        //protected const string VerdanaName = "Verdana";
        //protected const string LucidaName = "Lucida Console";
        //protected const string SymbolName = "Symbol";
        //protected const string WingdingsName = "Wingdings";

        // A font that never exists.
        //protected const string DummyFontName = "A-dummy-font";

        // A font that only exists for PFR in GDI or WPF build.
        // ReSharper disable once InconsistentNaming
        //protected const string SegoeUIName = "Segoe UI";

        // A font only exists for a special font resolver
        //protected const string XFilesName = "XFiles";
        //protected const string XFilesResolvedName = "X-Files";

        protected FontResolverTestsBase()
        {
            GlobalFontSettings.ResetFontManagement();
        }

        public void Dispose()
        {
            GlobalFontSettings.ResetFontManagement();
        }

#if true_ // DELETE
        protected void ArialShouldSucceed(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(ArialName, "Arial", style);
        }

        protected void ArialShouldFail(XFontStyleEx style = XFontStyleEx.Regular)
        {
            EnsureFail(ArialName, style);
        }

        protected void ArialShouldBeReplacedBy(string fontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(ArialName, fontName, style);
        }

        protected void DummyShouldFail(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureFail("Dummy", style);
        }

        protected void DummyShouldBeReplacedBy(string fontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess("Dummy", fontName, style);
        }

        // ReSharper disable once InconsistentNaming
        protected void SegoeUIShouldSucceed(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(SegoeUIName, SegoeUIName, style);
        }

        // ReSharper disable once InconsistentNaming
        protected void SegoeUIShouldFail(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureFail(SegoeUIName, style);
        }

        // ReSharper disable once InconsistentNaming
        protected void SegoeUIShouldBeReplacedBy(string fontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(SegoeUIName, fontName, style);
        }

        protected void XFilesShouldSucceed(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(XFilesName, XFilesResolvedName, style);
        }

        protected void XFilesShouldFail(XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureFail(XFilesName, style);
        }

        protected void XFilesShouldBeReplacedBy(string fontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            //EnsureSuccess(XFilesName, fontName, style);
        }


        void EnsureSuccess(string inputFontName, string resolvedFontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            var font = new XFont(inputFontName, 10, style);
            font.GlyphTypeface.FontName.Should().Be(resolvedFontName);
        }

        void EnsureFail(string inputFontName, XFontStyleEx style = XFontStyleEx.Regular)
        {
            var font = () => new XFont(inputFontName, 10, style);
            font.Should().Throw<InvalidOperationException>();
        }
#endif

        protected static string GetTempRoot(Type type) => $"unit-tests/{type.Namespace}/{type.Name}/";

        protected const string WindowsFontsPath = "C:/Windows/Fonts/";
    }
}
