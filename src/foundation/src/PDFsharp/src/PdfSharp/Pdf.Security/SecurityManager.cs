// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Pdf.Security
{
    using Internal;
    using PdfSharp.Internal;
    using PdfSharp.Pdf.IO;

    public class SecurityManager : ManagerBase
    {
        SecurityManager(PdfDocument document) : base(document)
        {
            Initialize();
        }

        void Initialize()
        {
            Document.EnsureNotDisposed();
            if (!IsInitialized)
            {
                IsInitialized = true;
            }
        }

        /// <summary>
        /// Gets or creates the SecurityManager singleton for the specified document.
        /// </summary>
        public static SecurityManager ForDocument(PdfDocument document)
            => document.SecurityManager ??= new(document);
        
        /// <summary>
        /// Gets the standard security handler and creates it, if not existing.
        /// </summary>
        public PdfStandardSecurityHandler SecurityHandler => GetSecurityHandler(Document);

        /// <summary>
        /// Gets the standard security handler and creates it, if not existing.
        /// </summary>
        public static PdfStandardSecurityHandler GetSecurityHandler(PdfDocument document)
        {
            return document.Trailer.SecurityHandler;
        }

        /// <summary>
        /// Gets the standard security handler, if existing and encryption is active.
        /// </summary>
        internal PdfStandardSecurityHandler? EffectiveSecurityHandler => GetEffectiveSecurityHandler(Document);

        /// <summary>
        /// Gets the standard security handler, if existing and encryption is active.
        /// </summary>
        internal static PdfStandardSecurityHandler? GetEffectiveSecurityHandler(PdfDocument document)
        {
            return document.Trailer.EffectiveSecurityHandler;
        }

        /// <summary>
        /// The user password of the document. Setting a password automatically sets the
        /// encryption type to the default encryption (Version 4 using AES) if no encryption was chosen by now.
        /// </summary>
        public string UserPassword
        {
            // Do not create SecurityHandler on get if not existing.
            internal get => GetUserPassword(Document);
            set => SecurityHandler.UserPassword = value;
        }

        /// <summary>
        /// Gets the user password of the document.
        /// </summary>
        internal static string GetUserPassword(PdfDocument document)
        {
            // Do not create SecurityHandler on get if not existing.
            return GetEffectiveSecurityHandler(document)?.UserPassword ?? "";
        }

        /// <summary>
        /// The owner password of the document. Setting a password automatically sets the
        /// encryption type to the default encryption (Version 4 using AES) if no encryption was chosen by now.
        /// </summary>
        public string OwnerPassword
        {
            // Do not create SecurityHandler on get if not existing.
            internal get => GetOwnerPassword(Document);
            set => SecurityHandler.OwnerPassword = value;
        }

        /// <summary>
        /// Gets the owner password of the document.
        /// </summary>
        internal static string GetOwnerPassword(PdfDocument document)
        {
            // Do not create SecurityHandler on get if not existing.
            return GetEffectiveSecurityHandler(document)?.OwnerPassword ?? "";
        }
        
        /// <summary>
         /// Do not encrypt the PDF file. Resets the user and owner password.
         /// </summary>
        public void SetEncryptionToNoneAndResetPasswords()
        {
            // Do not create SecurityHandler if not existing, as it is not needed for documents without encryption.
            EffectiveSecurityHandler?.SetEncryptionToNoneAndResetPasswords();
        }
        
        /// <summary>
        /// Set the encryption according to the given PdfDefaultEncryption.
        /// Allows setting the encryption automized using one single parameter.
        /// </summary>
        public void SetEncryption(PdfDefaultEncryption encryption)
        {
            // Do not create SecurityHandler to set it to PdfDefaultEncryption.None if there is no encryption by now.
            if (encryption == PdfDefaultEncryption.None && !IsEncrypted)
                return;

            SecurityHandler.SetEncryption(encryption);
        }

        /// <summary>
        /// Encrypt with Version 1 (RC4 and a file encryption key length of 40 bits).
        /// </summary>

        public void SetEncryptionToV1()
        {
            SecurityHandler.SetEncryptionToV1();
        }

        /// <summary>
        /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4).
        /// </summary>
        /// <param name="length">The file encryption key length - a multiple of 8 from 40 to 128 bit.</param>
        public void SetEncryptionToV2(int length = 40)
        {
            SecurityHandler.SetEncryptionToV2(length);
        }

        /// <summary>
        /// Encrypt with Version 2 (RC4 and a file encryption key length of more than 40 bits, PDF 1.4) with a file encryption key length of 128 bits.
        /// This was the default encryption in PDFsharp 1.5.
        /// </summary>
        public void SetEncryptionToV2With128Bits()
        {
            SecurityHandler.SetEncryptionToV2With128Bits();
        }

        /// <summary>
        /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using RC4.
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        // ReSharper disable once InconsistentNaming
        public void SetEncryptionToV4UsingRC4(bool encryptMetadata = true)
        {
            SecurityHandler.SetEncryptionToV4UsingRC4(encryptMetadata);
        }

        /// <summary>
        /// Encrypt with Version 4 (RC4 or AES and a file encryption key length of 128 bits using a crypt filter, PDF 1.5) using AES (PDF 1.6).
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        public void SetEncryptionToV4UsingAES(bool encryptMetadata = true)
        {
            SecurityHandler.SetEncryptionToV4UsingAES(encryptMetadata);
        }

        /// <summary>
        /// Encrypt with Version 5 (AES and a file encryption key length of 256 bits using a crypt filter, PDF 2.0).
        /// </summary>
        /// <param name="encryptMetadata">The document metadata stream shall be encrypted (default: true).</param>
        public void SetEncryptionToV5(bool encryptMetadata = true)
        {
            SecurityHandler.SetEncryptionToV5(encryptMetadata);
        }

        /// <summary>
        /// A human-readable string to display the used encryption method.
        /// The Version number is followed by brackets containing the valid settings for that encryption
        /// (revision, algorithms, key length range, [minimum PDF version]).
        /// The actual settings are displayed afterward
        /// (revision, [algorithm], key length, [don’t encrypt metadata]).
        /// </summary>
        public string EncryptionTypeString => GetEncryptionTypeString(Document);

        /// <summary>
        /// A human-readable string to display the used encryption method.
        /// The Version number is followed by brackets containing the valid settings for that encryption
        /// (revision, algorithms, key length range, [minimum PDF version]).
        /// The actual settings are displayed afterward
        /// (revision, [algorithm], key length, [don’t encrypt metadata]).
        /// </summary>
        public static string GetEncryptionTypeString(PdfDocument document)
        {
            // Do not create SecurityHandler if there is no encryption by now.
            return GetEffectiveSecurityHandler(document)?.EncryptionTypeString ?? "None";
        }

        /// <summary>
        /// Returns true, if the standard security handler exists and encryption is active.
        /// </summary>
        public bool IsEncrypted => IsDocumentEncrypted(Document);

        /// <summary>
        /// Returns true, if the standard security handler exists and encryption is active.
        /// </summary>
        public static bool IsDocumentEncrypted(PdfDocument document)
        {
            return GetEffectiveSecurityHandler(document) != null;
        }

        /// <summary>
        /// Indicates that the encryption of an opened document shall not be changed.
        /// </summary>
        public bool DoNotResetEncryption
        {
            get => SecurityHandler.DoNotResetEncryption;
            set => SecurityHandler.DoNotResetEncryption = value;
        }

        /// <summary>
        /// Indicates whether the document is opened with full permission.
        /// Returns true unless an owner password secured document was opened with the user password.
        /// </summary>
        public bool HasFullPermission
        {
            get
            {
                // For documents without encryption DocumentPasswordValidity is not set: Return true (full permission).
                if (DocumentPasswordValidity == null)
                    return true;

                // For only with a user password encrypted documents:
                // Opened with the correct password, validation returns PasswordValidity.OwnerPassword (as there is no higher permission defined).

                // For only with an owner password encrypted documents:
                // Opened with the correct password, validation returns PasswordValidity.OwnerPassword.
                // Opened without a password, validation returns PasswordValidity.UserPassword (as there is no user password, we have user rights).

                // For with user and owner password encrypted documents:
                // Opened with the owner password, validation returns PasswordValidity.OwnerPassword.
                // Opened with the user password, validation returns PasswordValidity.UserPassword.

                // If an encrypted document was opened with an invalid password, validation returns PasswordValidity.Invalid - but this causes an exception on loading.

                // So, the following line gives the correct return value.
                return DocumentPasswordValidity == PasswordValidity.OwnerPassword;
            }
        }

        internal PasswordValidity? DocumentPasswordValidity { get; set; }

        /// <summary>
        /// Determines whether the document can be saved.
        /// </summary>
        internal bool CanSave(ref string message)
        {
            return CanSave(Document, ref message);
        }
        /// <summary>
        /// Determines whether the document can be saved.
        /// </summary>
        internal static bool CanSave(PdfDocument document, ref string message)
        {
            if (IsDocumentEncrypted(document))
            {
                var securityManager = ForDocument(document);
                if (securityManager.DoNotResetEncryption)
                    return true;

                if (String.IsNullOrEmpty(securityManager.UserPassword) && String.IsNullOrEmpty(securityManager.OwnerPassword))
                {
                    message = PsMsgs.UserOrOwnerPasswordRequired;
                    return false;
                }
            }

            return true;
        }

        #region Permissions

        /// <summary>
        /// Permits printing the document. Should be used in conjunction with PermitFullQualityPrint.
        /// </summary>
        public bool PermitPrint
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitPrint) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitPrint;
                else
                    permissions &= ~PdfUserAccessPermission.PermitPrint;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits modifying the document.
        /// </summary>
        public bool PermitModifyDocument
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitModifyDocument) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitModifyDocument;
                else
                    permissions &= ~PdfUserAccessPermission.PermitModifyDocument;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits content copying or extraction.
        /// </summary>
        public bool PermitExtractContent
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitExtractContent) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitExtractContent;
                else
                    permissions &= ~PdfUserAccessPermission.PermitExtractContent;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits commenting the document.
        /// </summary>
        public bool PermitAnnotations
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitAnnotations) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitAnnotations;
                else
                    permissions &= ~PdfUserAccessPermission.PermitAnnotations;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits filling of form fields.
        /// </summary>
        public bool PermitFormsFill
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitFormsFill) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitFormsFill;
                else
                    permissions &= ~PdfUserAccessPermission.PermitFormsFill;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits to insert, rotate, or delete pages and create bookmarks or thumbnail images even if
        /// PermitModifyDocument is not set.
        /// </summary>
        public bool PermitAssembleDocument
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitAssembleDocument) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitAssembleDocument;
                else
                    permissions &= ~PdfUserAccessPermission.PermitAssembleDocument;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Permits to print in high quality. insert, rotate, or delete pages and create bookmarks or thumbnail images
        /// even if PermitModifyDocument is not set.
        /// </summary>
        public bool PermitFullQualityPrint
        {
            get => (SecurityHandler.Permissions & PdfUserAccessPermission.PermitFullQualityPrint) != 0;
            set
            {
                var permissions = SecurityHandler.Permissions;
                if (value)
                    permissions |= PdfUserAccessPermission.PermitFullQualityPrint;
                else
                    permissions &= ~PdfUserAccessPermission.PermitFullQualityPrint;
                SecurityHandler.Permissions = permissions;
            }
        }

        /// <summary>
        /// Returns true if there are permissions set to zero, that were introduced with security handler revision 3.
        /// </summary>
        /// <param name="permission">The permission uint value containing the PdfUserAccessPermission flags.</param>
        public static bool HasPermissionsOfRevision3OrHigherSetTo0(uint permission)
        {
            var forbidFormsFill = (permission & (uint)PdfUserAccessPermission.PermitFormsFill) == 0;
            var forbidAssembleDocument = (permission & (uint)PdfUserAccessPermission.PermitAssembleDocument) == 0;
            var forbidFullQualityPrint = (permission & (uint)PdfUserAccessPermission.PermitFullQualityPrint) == 0;

            return forbidFormsFill || forbidAssembleDocument || forbidFullQualityPrint;
        }
#endregion
    }
}
