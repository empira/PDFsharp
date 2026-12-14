// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Logging;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Annotations;
using PdfSharp.Pdf.Internal;

// v7.0.0 TODO review

namespace PdfSharp.Pdf.Forms
{
    /// <summary>
    /// TODO: Needed?
    /// Represents an Acro field that has no type entry (/FT) nor has a widget annotation part.
    /// </summary>
    public class PdfFormFieldNode : PdfFormField
    {
        // Reference 2.0: 12.7.4  Field dictionaries / Page 530

        internal PdfFormFieldNode(PdfDocument document)
            : base(document)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfFormFieldNode" /> class.
        /// </summary>
        protected PdfFormFieldNode(PdfDictionary dict)
            : base(dict)
        { }
        
        /// <summary>
        /// Gets the actual type of the field with inheritance considered.
        /// </summary>
        public override Type FieldType
        {
            get
            {
                // PdfFormFieldNode doesn’t define the field type, so we ask the parent.
                var parent = Parent;
                if (parent != null)
                    return parent.FieldType;

                // If FieldType could not be determined via the parent, return the type of PdfFormFieldNode
                PdfSharpLogHost.Logger.LogWarning($"No field type can be determined for the field with the ID '{ObjectNumber}'. PdfFormFieldNode is used as field type.");

                return typeof(PdfFormFieldNode);
            }
        }
    }
}
