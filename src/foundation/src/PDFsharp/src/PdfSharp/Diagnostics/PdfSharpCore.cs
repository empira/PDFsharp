// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Internal;
using PdfSharp.Fonts;
using PdfSharp.Internal.OpenType;
using PdfSharp.Logging;

namespace PdfSharp.Diagnostics
{
    /// <summary>
    /// A helper class for central configuration.
    /// </summary>
    public static class PdfSharpCore
    {
        /// <summary>
        /// Resets PDFsharp to a state equivalent to the state after
        /// the assemblies are loaded.
        /// Intended for unit testing only.
        /// </summary>
        public static void ResetAll()
        {
            Capabilities.ResetAll();
            GlobalFontSettings.ResetAll();
            PdfSharpLogHost.ResetLogging();
            PsGlobals.RecreatePsGlobals();
            OtGlobals.RecreateOtGlobals();

            //if (FontFactory.HasFontSources)
            //    throw new InvalidOperationException("Internal error.");
        }

        /// <summary>
        /// Resets the font management equivalent to the state after
        /// the assemblies are loaded.
        /// Intended for unit testing only.
        /// </summary>
        public static void ResetFontManagement()
        {
            GlobalFontSettings.ResetAll(true);
            OtGlobals.RecreateOtGlobals();
            PsGlobals.Global.IncrementVersion();
        }
    }

    /// <summary>
    /// Allows access to internal stuff for debugging purposes.
    /// </summary>
    public static class PdfSharpDiagnostics // TODO FILE PdfSharpDiagnostics.cs
    {
        /// <summary>
        /// Gets the internal state of the PS font caches.
        /// </summary>
        public static string GetFontCachesState() => FontFactory.GetFontCachesState();

        /// <summary>
        /// Checks all OpenType caches.
        /// </summary>
        public static string CheckAllCaches(int fontSourceCount, int fontFaceCount,
            int glyphTypefaceCount, int fontFamilyCount)
        {
            return OtGlobals.CreateDebugHelper().CheckAllCaches(fontSourceCount, fontFaceCount,
                 glyphTypefaceCount, fontFamilyCount);
        }
    }
}
