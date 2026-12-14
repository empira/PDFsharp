// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

namespace PdfSharp.Pdf.Security
{
    /// <summary>
    /// Encapsulates access to the security settings of a PDF document.
    /// </summary>
    [Obsolete("Use SecurityManager instead.")]
    public sealed class PdfSecuritySettings
    {
        internal PdfSecuritySettings(PdfDocument document)
        {
            _document = document;
        }

        readonly PdfDocument _document;

        /// <summary>
        /// Indicates whether the document is opened with full permission.
        /// Returns true unless an owner password secured document was opened with the user password.
        /// </summary>
        public bool HasFullPermission => SecurityManager.ForDocument(_document).HasFullPermission;

        /// <summary>
        /// Sets the user password of the document. Setting a password automatically sets the
        /// encryption type to the default encryption (Version 4 using AES) if no encryption was chosen by now.
        /// </summary>
        public string UserPassword
        {
            set => SecurityManager.ForDocument(_document).UserPassword = value;
        }

        /// <summary>
        /// Sets the owner password of the document. Setting a password automatically sets the
        /// encryption type to the default encryption (Version 4 using AES) if no encryption was chosen by now.
        /// </summary>
        public string OwnerPassword
        {
            set => SecurityManager.ForDocument(_document).SecurityHandler.OwnerPassword = value;
        }

        /// <summary>
        /// Returns true, if the standard security handler exists and encryption is active.
        /// </summary>
        public bool IsEncrypted => SecurityManager.ForDocument(_document).IsEncrypted;
        
#region Permissions

        /// <summary>
        /// Permits printing the document. Should be used in conjunction with PermitFullQualityPrint.
        /// </summary>
        public bool PermitPrint
        {
            get => SecurityManager.ForDocument(_document).PermitPrint;
            set => SecurityManager.ForDocument(_document).PermitPrint = value;
        }

        /// <summary>
        /// Permits modifying the document.
        /// </summary>
        public bool PermitModifyDocument
        {
            get => SecurityManager.ForDocument(_document).PermitModifyDocument;
            set => SecurityManager.ForDocument(_document).PermitModifyDocument = value;
        }

        /// <summary>
        /// Permits content copying or extraction.
        /// </summary>
        public bool PermitExtractContent
        {
            get => SecurityManager.ForDocument(_document).PermitExtractContent;
            set => SecurityManager.ForDocument(_document).PermitExtractContent = value;
        }

        /// <summary>
        /// Permits commenting the document.
        /// </summary>
        public bool PermitAnnotations
        {
            get => SecurityManager.ForDocument(_document).PermitAnnotations;
            set => SecurityManager.ForDocument(_document).PermitAnnotations = value;
        }

        /// <summary>
        /// Permits filling of form fields.
        /// </summary>
        public bool PermitFormsFill
        {
            get => SecurityManager.ForDocument(_document).PermitFormsFill;
            set => SecurityManager.ForDocument(_document).PermitFormsFill = value;
        }

        /// <summary>
        /// Permits to insert, rotate, or delete pages and create bookmarks or thumbnail images even if
        /// PermitModifyDocument is not set.
        /// </summary>
        public bool PermitAssembleDocument
        {
            get => SecurityManager.ForDocument(_document).PermitAssembleDocument;
            set => SecurityManager.ForDocument(_document).PermitAssembleDocument = value;
        }

        /// <summary>
        /// Permits to print in high quality. insert, rotate, or delete pages and create bookmarks or thumbnail images
        /// even if PermitModifyDocument is not set.
        /// </summary>
        public bool PermitFullQualityPrint
        {
            get => SecurityManager.ForDocument(_document).PermitFullQualityPrint;
            set => SecurityManager.ForDocument(_document).PermitFullQualityPrint = value;
        }

        /// <summary>
        /// Returns true if there are permissions set to zero, that were introduced with security handler revision 3.
        /// </summary>
        /// <param name="permission">The permission uint value containing the PdfUserAccessPermission flags.</param>
        public static bool HasPermissionsOfRevision3OrHigherSetTo0(uint permission) => SecurityManager.HasPermissionsOfRevision3OrHigherSetTo0(permission);
#endregion
    }
}
