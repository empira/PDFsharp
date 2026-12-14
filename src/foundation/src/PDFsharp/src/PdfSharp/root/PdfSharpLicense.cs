// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.License;

namespace PdfSharp
{
    /// <summary>
    /// Static license manager for setting or loading the license keys.
    /// </summary>
    public static class PdfSharpLicense
    {
        static PdfSharpLicense()
        {
            PdfSharpLicenseImpl.Initialize();
        }

        /// <summary>
        /// Loads a license from a base64String.
        /// For more information see https://docs.pdfsharp.net/link/license-loading.html
        /// </summary>
        public static void LoadLicense(string licenseString)
        {
            PdfSharpLicenseImpl.LoadLicense(licenseString);
        }

        /// <summary>
        /// Sets the AGPL license.
        /// For more information see  https://docs.pdfsharp.net/link/license-loading.html
        /// </summary>
        public static void SetAgplLicense()
        {
            PdfSharpLicenseImpl.SetAgplLicense();
        }

        /// <summary>
        /// Unloads the current license.
        /// </summary>
        internal static void ResetLicense()
        {
            PdfSharpLicenseImpl.ResetLicense();
        }

        /// <summary>
        /// Returns true if the loaded license is valid for the current release line.
        /// </summary>
        internal static bool HasValidLicense()
        {
            return PdfSharpLicenseImpl.HasValidLicense();
        }

        /// <summary>
        /// Ensure that the current license is valid for the current release line.
        /// </summary>
        internal static void CheckLicense()
        {
            try // TODO: Improve no-license feedback. Remove try/catch and edit other "Improve no-license feedback" todos.
            {
                PdfSharpLicenseImpl.CheckLicense();
            }
            catch (PdfSharpLicenseException e)
            {
                if (e.Message == "The loaded license is not valid.")
                    throw new PdfSharpLicenseException("The loaded license is not valid or no license has been chosen yet.\n" +
                                                       "Use PdfSharpLicense to select the AGPL license (SetAgplLicense()) or load a commercial license (LoadLicense()).\n" +
                                                       "AGPL comes with the restriction that your project has to be open‑source and licensed with an AGPL license as well.\n" +
                                                       "If your project is closed‑source or not AGPL licensed, you have to buy and load a commercial license.\n" +
                                                       "With the commercial license you can use the libraries in proprietary, closed‑source, internal, hosted, SaaS, " +
                                                       "and commercial applications and services.");
                throw;
            }
        }
    }
}
