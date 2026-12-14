// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

#pragma warning disable 1591 // Because this is preview code.

using System.Diagnostics.CodeAnalysis;

namespace PdfSharp.Internal
{
    /// <summary>
    /// Experimental throw helper.
    /// </summary>
    // ReSharper disable once InconsistentNaming
    class TH2
    {
        // Microsoft throws in the helper function. Maybe this creates less code.
        // But we decided to throw at the position where the problem happens. 
        // Therefore, we only compose the exception here and return it.

        public static InvalidOperationException InvalidOperationException_ToDo(
                string? info = null)
        {
            var message = info == null
                ? "Here is something to do."
                : $"Here is something to do: {info}";

            return new(message);
        }

        [DoesNotReturn]
        public static void ThrowInvalidOperationException_ToDo(
                string? info = null)
            => throw InvalidOperationException_ToDo(info);

        public static NotImplementedException NotImplementedException(
                string? info = null,
                Exception? innerException = null)
        {
            var message = info == null
                ? "Here is something to do."
                : $"Here is something to do: {info}";

            return innerException == null
                ? new(message)
                : new(message, innerException);
        }

        [DoesNotReturn]
        public static void ThrowNotImplementedException(
                string? info = null,
                Exception? innerException = null)
            => throw NotImplementedException(info);

        [DoesNotReturn]
        internal static void ThrowInvalidOperationException_HandleIsNotPinned()
        {
            // throw new InvalidOperationException(SR.InvalidOperation_HandleIsNotPinned);
            throw new Exception();
        }

        //[DoesNotReturn]
        //internal static void ThrowValueArgumentOutOfRange_NeedNonNegNumException()
        //{
        //    throw GetArgumentOutOfRangeException(ExceptionArgument.value,
        //        ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
        //}

        //static ArgumentException GetArgumentException(ExceptionResource resource)
        //{
        //    return new ArgumentException(GetResourceString(resource));
        //}

        #region SASLprep
        public static ArgumentException ArgumentException_WrappingSASLprepException(Exception innerException) =>
            new("An error occurred while processing the password.", innerException);

        public static ArgumentException ArgumentException_SASLprepProhibitedCharacter(int codePoint, int position) =>
            new($"Prohibited character '0x{codePoint:X}' at position {position}.");

        public static ArgumentException ArgumentException_SASLprepProhibitedUnassignedCodepoint(int codePoint, int position) =>
            new($"Prohibited unassigned code point '0x{codePoint:X}' at position {position}.");

        public static ArgumentException ArgumentException_SASLprepRandALCatAndLCatCharacters() =>
            new("Violation of bidirectional character requirements. String contains RandALCat characters, but also LCat characters.");

        public static ArgumentException ArgumentException_SASLprepRandALCatButFirstOrLastDivergent() =>
            new("Violation of bidirectional character requirements. String contains RandALCat characters, but the first or last character is not RandALCat.");
        #endregion
    }
}
