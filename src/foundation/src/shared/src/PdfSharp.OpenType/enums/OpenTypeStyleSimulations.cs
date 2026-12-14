// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Internal.OpenType
{
    /// <summary>
    /// Defines the simulation styles of an OpenType glyph typeface.
    /// </summary>
    [Flags]
    public enum OpenTypeStyleSimulations
    {
        // Keep values are identical to WPF StyleSimulations.

        /// <summary>
        /// No font style simulation
        /// </summary>
        None = 0,

        /// <summary>
        /// Bold style simulation
        /// </summary>
        BoldSimulation = 1,

        /// <summary>
        /// Italic style simulation
        /// </summary>
        ItalicSimulation = 2,

        /// <summary>
        /// Bold and Italic style simulation.
        /// </summary>
        BoldItalicSimulation = BoldSimulation | ItalicSimulation
    }
}
