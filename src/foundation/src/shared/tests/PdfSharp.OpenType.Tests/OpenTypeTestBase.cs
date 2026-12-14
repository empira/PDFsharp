// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Quality.Testing;
using Xunit;

namespace PdfSharp.OpenType.Tests
{
    [Collection("PDFsharp")]
    public class OpenTypeTestBase : PdfSharpTestBase
    {
        const string WinPath = "C:\\Windows\\Fonts\\";

        protected OpenTypeTestBase()
        { }

        public Uri ArialUri => new(WinPath + "arial.ttf");
        public Uri ArialBlackUri => new(WinPath + "ariblk.ttf");
        public Uri ArialBoldUri => new(WinPath + "arialbd.ttf");
        public Uri ArialItalicUri => new(WinPath + "ariali.ttf");
        public Uri ArialBoldItalicUri => new(WinPath + "arialbi.ttf");

        public Uri TimesNewRomanUri => new(WinPath + "times.ttf");
        public Uri TimesNewRomanBoldUri => new(WinPath + "timesbd.ttf");
        public Uri TimesNewRomanItalicUri => new(WinPath + "timesi.ttf");
        public Uri TimesNewRomanBoldItalicUri => new(WinPath + "timesbi.ttf");

        //new ("Courier New", TypefaceInfo.FontSimulation.None, "cour"),
        //new ("Courier New Bold", TypefaceInfo.FontSimulation.None, "courbd"),
        //new ("Courier New Italic", TypefaceInfo.FontSimulation.None, "couri"),
        //new ("Courier New Bold Italic", TypefaceInfo.FontSimulation.None, "courbi"),

        //new ("Verdana", TypefaceInfo.FontSimulation.None, "verdana"),
        //new ("Verdana Bold", TypefaceInfo.FontSimulation.None, "verdanab"),
        //new ("Verdana Italic", TypefaceInfo.FontSimulation.None, "verdanai"),
        //new ("Verdana Bold Italic", TypefaceInfo.FontSimulation.None, "verdanaz"),

        //new ("Lucida Console", TypefaceInfo.FontSimulation.None, "lucon"),
        //new ("Lucida Console Bold", TypefaceInfo.FontSimulation.Bold, "lucon"),
        //new ("Lucida Console Italic", TypefaceInfo.FontSimulation.Italic, "lucon"),
        //new ("Lucida Console Bold Italic", TypefaceInfo.FontSimulation.Both, "lucon"),

        //new ("Symbol", TypefaceInfo.FontSimulation.None, "symbol"),
        //new ("Symbol Bold", TypefaceInfo.FontSimulation.Bold, "symbol"),
        //new ("Symbol Italic", TypefaceInfo.FontSimulation.Italic, "symbol"),
        //new ("Symbol Bold Italic", TypefaceInfo.FontSimulation.Both, "symbol"),

    }
}
