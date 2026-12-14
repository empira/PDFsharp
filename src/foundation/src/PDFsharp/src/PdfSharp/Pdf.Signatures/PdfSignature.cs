// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

// v7.0.0 TODO review

namespace PdfSharp.Pdf.Signatures
{
    /// <summary>
    /// The signature dictionary added to a PDF file when it is to be signed.
    /// </summary>
    public sealed class PdfSignature : PdfDictionary
    {
        ///// <summary>
        ///// Initializes a new instance of the <see cref="PdfSignature"/> class.
        ///// </summary>
        //public PdfSignature()
        //{ }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfSignature"/> class.
        /// </summary>
        public PdfSignature(PdfDocument document) : base(document)
        { }

        /// <summary>
        /// Initializes a new instance of this class using the elements of the specified dictionary.
        /// After this type transformation the specified dictionary is dead and cannot be used anymore.
        /// </summary>
        internal PdfSignature(PdfDictionary dict) : base(dict)
        { }

        ///// <summary>
        ///// Encrypts the given bytes. Returns true if the crypt filter encrypted the bytes, or false, if the security handler shall do it.
        ///// </summary>
        //internal abstract bool EncryptForEnteredObject(ref byte[] bytes);

        ///// <summary>
        ///// Decrypts the given bytes. Returns true if the crypt filter decrypted the bytes, or false, if the security handler shall do it.
        ///// </summary>
        //internal abstract bool DecryptForEnteredObject(ref byte[] bytes);

        /// <summary>
        /// Predefined keys of this dictionary.
        /// The description comes from PDF 1.4 Reference.
        /// </summary>
        public class Keys : KeysBase
        {
            // Reference 2.0: Table 255 — Entries in a signature dictionary / Page 569

            // ReSharper disable InconsistentNaming

            /// <summary>
            /// (Optional if Sig; Required if DocTimeStamp) The type of PDF object that this dictionary
            /// describes; if present, shall be Sig for a signature dictionary or DocTimeStamp for a
            /// timestamp signature dictionary.
            /// The default value is: Sig.
            /// </summary>
            [KeyInfo(KeyType.Name | KeyType.Optional)]
            public const string Type = "/Type";

            /// <summary>
            /// (Required; inheritable) The name of the preferred signature handler to use when validating
            /// this signature. If the Prop_Build entry is not present, it shall be also the name of
            /// the signature handler that was used to create the signature. If Prop_Build is present,
            /// it may be used to determine the name of the handler that created the signature (which
            /// is typically the same as Filter but is not needed to be). A PDF processor may substitute
            /// a different handler when verifying the signature, as long as it supports the specified
            /// SubFilter format. Example signature handlers are Adobe.PPKLite, Entrust.PPKEF, CICI.SignIt,
            /// and VeriSign.PPKVS. The name of the filter (i.e. signature handler) shall be identified
            /// in accordance with the rules defined in Annex E, "Extending PDF".
            /// </summary>
            [KeyInfo(KeyType.Name | KeyType.Required)]
            public const string Filter = "/Filter";

            /// <summary>
            /// (Optional) A name that describes the encoding of the signature value and key information
            /// in the signature dictionary. A PDF processor may use any handler that supports this
            /// format to validate the signature.
            /// (PDF 1.6) The following values for public-key cryptographic signatures should be used:
            /// adbe.x509.rsa_sha1, adbe.pkcs7.detached, adbe.pkcs7.sha1, ETSI.CAdES.detached (PDF 2.0)
            /// and ETSI.RFC3161 (PDF 2.0).
            /// (PDF 2.0) When the Type of this dictionary is DocTimeStamp, the SubFilter value should
            /// be ETSI.RFC3161 and when the Type of this dictionary is Sig (possibly by default) any
            /// of the values may be used except ETSI.RFC3161(see 12.8.3, "Signature interoperability").
            /// Other values may be defined by developers, and when used, shall be prefixed with the
            /// registered developer identification.All prefix names shall be registered (see Annex E,
            /// "Extending PDF"). The prefix "adbe" and the prefix "ETSI" have been registered by
            /// Adobe Systems and ETSI, respectively, and the subfilter names listed above and defined
            /// in 12.8.3, "Signature interoperability" and 12.8.5, "Document timestamp (DTS) dictionary"
            /// may be used by any developer.
            /// The values adbe.x509.rsa_sha1 and adbe.pkcs7.sha1 have been deprecated with PDF 2.0.
            /// To support backward compatibility, PDF readers should process these values for this key,
            /// but PDF writers shall not use this value for this key.
            /// </summary>
            [KeyInfo(KeyType.Name | KeyType.Optional)]
            public const string SubFilter = "/SubFilter";

            /// <summary>
            /// (Required) The signature value. When ByteRange is present, the value shall be a hexadecimal
            /// string (see 7.3.4.3, "Hexadecimal strings") representing the value of the byte range
            /// digest.
            /// For public-key signatures, Contents should be either a DER - encoded PKCS #1 binary
            /// data object, a DER-encoded CMS binary data object or a DER-encoded CMS SignedData
            /// binary data object.
            /// For document timestamp signatures, Contents shall be the TimeStampToken as specified
            /// in Internet RFC 3161 as updated by Internet RFC 5816. The value of the messageImprint
            /// field within the TimeStampToken shall be a hash of the bytes of the document indicated
            /// by the ByteRange and the ByteRange shall specify the complete PDF file contents (excepting
            /// the Contents value).
            /// Space for the Contents value shall be allocated before the message digest is computed
            /// (see 7.3.4, "String objects").
            /// </summary>
            [KeyInfo(KeyType.String | KeyType.Required)]
            public const string Contents = "/Contents";

            /// <summary>
            /// (Required when SubFilter is adbe.x509.rsa_sha1) An array of byte strings that shall
            /// represent the X.509 certificate chain used when signing and verifying signatures that
            /// use public-key cryptography, or a byte string if the chain has only one entry. The
            /// signing certificate shall appear first in the array; it shall be used to verify the
            /// signature value in Contents, and the other certificates shall be used to verify the
            /// authenticity of the signing certificate.
            /// If SubFilter is adbe.pkcs7.detached or adbe.pkcs7.sha1, this entry shall not be used,
            /// and the certificate chain shall be put in the CMS envelope in Contents.
            /// If SubFilter is ETSI.CAdES.detached or ETSI.RFC3161, this entry shall not be used,
            /// and the certificate chain shall be put in the DER-encoded CMS SignedData object in
            /// Contents.
            /// </summary>
            [KeyInfo(KeyType.ByteStringOrArray)]
            public const string Cert = "/Cert";

            /// <summary>
            /// (Required for all signatures that are part of a signature field and usage rights signatures
            /// referenced from the UR3 entry in the permissions dictionary; shall be direct objects)
            /// An array of pairs of integers (starting byte offset, length in bytes) that shall describe
            /// the exact byte range for the digest calculation. Multiple discontiguous byte ranges
            /// shall be used to describe a digest that does not include the signature value (the Contents
            /// entry) itself.
            /// If SubFilter is ETSI.CAdES.detached or ETSI.RFC3161, the ByteRange shall cover the entire
            /// PDF file, including the signature dictionary but excluding the Contents value.
            /// When a byte range digest is present, all values in the signature dictionary shall be
            /// direct objects.
            /// </summary>
            [KeyInfo(KeyType.Array | KeyType.Required)]
            public const string ByteRange = "/ByteRange";

            /// <summary>
            /// (Optional; PDF 1.5) An array of signature reference dictionaries (see "Table 256 —
            /// Entries in a signature reference dictionary"). If SubFilter is ETSI.RFC3161, this entry
            /// shall not be used.
            /// </summary>
            [KeyInfo("1.5", KeyType.Array | KeyType.Optional)]
            public const string Reference = "/Reference";

            /// <summary>
            /// (Optional) An array of three integers that shall specify changes to the document that
            /// have been made between the previous signature and this signature: in this order, the
            /// number of pages altered, the number of fields altered, and the number of fields filled in.
            /// The ordering of signatures shall be determined by the value of ByteRange.Since each
            /// signature results in an incremental save, later signatures have a greater length value.
            /// If SubFilter is ETSI.RFC3161, this entry shall not be used.
            /// </summary>
            [KeyInfo(KeyType.Array | KeyType.Optional)]
            public const string Changes = "/Changes";

            /// <summary>
            /// (Optional) The name of the person or authority signing the document. This value should
            /// be used only when it is not possible to extract the name from the signature.
            /// EXAMPLE 1 From the certificate of the signer.
            /// If SubFilter is ETSI.RFC3161, this entry should not be used and should be ignored by
            /// a PDF processor.
            /// </summary>
            [KeyInfo(KeyType.TextString | KeyType.Optional)]
            public const string Name = "/Name";

            /// <summary>
            /// (Optional) The time of signing. Depending on the signature handler, this may be a normal
            /// unverified computer time or a time generated in a verifiable way from a secure time server.
            /// This value should be used only when the time of signing is not available in the signature.
            /// If SubFilter is ETSI.RFC3161, this entry should not be used and should be ignored by
            /// a PDF processor.
            /// EXAMPLE 2 A timestamp can be embedded in a CMS binary data object (see 12.8.3.3,
            /// "CMS (PKCS #7) signatures").
            /// </summary>
            [KeyInfo(KeyType.Date | KeyType.Optional)]
            public const string M = "/M";

            /// <summary>
            /// (Optional) The CPU host name or physical location of the signing. If SubFilter is
            /// ETSI.RFC3161, this entry should not be used and should be ignored by a PDF processor.
            /// </summary>
            [KeyInfo(KeyType.TextString | KeyType.Optional)]
            public const string Location = "/Location";

            /// <summary>
            /// (Optional) The reason for the signing, such as (I agree…). If SubFilter is ETSI.RFC3161,
            /// this entry should not be used and should be ignored by a PDF processor.
            /// </summary>
            [KeyInfo(KeyType.TextString | KeyType.Optional)]
            public const string Reason = "/Reason";

            /// <summary>
            /// (Optional) Information provided by the signer to enable a recipient to contact the signer
            /// to verify the signature. If SubFilter is ETSI.RFC3161, this entry should not be used
            /// and should be ignored by a PDF processor.
            /// EXAMPLE 3 A phone number.
            /// </summary>
            [KeyInfo(KeyType.TextString | KeyType.Optional)]
            public const string ContactInfo = "/ContactInfo";

            /// <summary>
            /// (Optional; deprecated in PDF 2.0) The version of the signature handler that was used
            /// to create the signature. (PDF 1.5) This entry shall not be used, and the information
            /// shall be stored in the Prop_Build dictionary.
            /// </summary>
            [KeyInfo(KeyType.Integer | KeyType.Optional)]
            public const string R = "/R";

            /// <summary>
            /// (Optional; PDF 1.5) The version of the signature dictionary format. It corresponds to
            /// the usage of the signature dictionary in the context of the value of SubFilter. The
            /// value is 1 if the Reference dictionary shall be considered critical to the validation
            /// of the signature.
            /// If SubFilter is ETSI.RFC3161, this V value shall be 0 (possibly by default).
            /// Default value: 0.
            /// </summary>
            [KeyInfo("1.5", KeyType.Integer | KeyType.Optional)]
            public const string V = "/V";

            /// <summary>
            /// (Optional; PDF 1.5) A dictionary that may be used by a signature handler to record
            /// information that captures the state of the computer environment used for signing, such
            /// as the name of the handler used to create the signature, software build date, version,
            /// and operating system.
            /// The use of this dictionary is defined by Adobe PDF Signature Build Dictionary Specification,
            /// which provides implementation guidelines.
            /// </summary>
            [KeyInfo("1.5", KeyType.Dictionary | KeyType.Optional)]
            public const string Prop_Build = "/Prop_Build";

            /// <summary>
            /// (Optional; PDF 1.5) The number of seconds since the signer was last authenticated, used
            /// in claims of signature repudiation. It should be omitted if the value is unknown. If
            /// SubFilter is ETSI.RFC3161, this entry shall not be used.
            /// </summary>
            [KeyInfo("1.5", KeyType.Integer | KeyType.Optional)]
            public const string Prop_AuthTime = "/Prop_AuthTime";

            /// <summary>
            /// (Optional; PDF 1.5) The method that shall be used to authenticate the signer, used in
            /// claims of signature repudiation. Valid values shall be PIN, Password, and Fingerprint.
            /// If SubFilter is ETSI.RFC3161, this entry shall not be used.
            /// </summary>
            [KeyInfo("1.5", KeyType.Name | KeyType.Optional)]
            public const string Prop_AuthType = "/Prop_AuthType";

            /// <summary>
            /// Gets the KeysMeta for these keys.
            /// </summary>
            internal static DictionaryMeta Meta => _meta ??= CreateMeta(typeof(Keys));

            static DictionaryMeta? _meta;
            // ReSharper restore InconsistentNaming
        }

        /// <summary>
        /// Gets the KeysMeta of this dictionary type.
        /// </summary>
        internal override DictionaryMeta Meta => Keys.Meta;
    }
}
