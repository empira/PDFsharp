// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using FluentAssertions;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Filters;
using Xunit;

namespace PdfSharp.Tests.Filters
{
    [Collection("PDFsharp")]
    public class FilteringTests
    {
        /// <summary>
        /// Files in the wild mix the single value and the array form of /Filter and /DecodeParms.
        /// Such combinations must be decoded instead of throwing
        /// "'Byte[]' must not be null here.".
        /// </summary>
        [Fact]
        public void Decode_accepts_filter_name_with_decode_parms_array()
        {
            var data = Encode("Filter name, DecodeParms array.");
            var decodeParms = new PdfArray();
            decodeParms.Elements.Add(new PdfDictionary());

            var result = Filtering.Decode(data, new PdfName("/FlateDecode"), decodeParms);

            Text(result).Should().Be("Filter name, DecodeParms array.");
        }

        [Fact]
        public void Decode_accepts_filter_array_with_decode_parms_dictionary()
        {
            var data = Encode("Filter array, DecodeParms dictionary.");
            var filter = new PdfArray();
            filter.Elements.Add(new PdfName("/FlateDecode"));

            var result = Filtering.Decode(data, filter, new PdfDictionary());

            Text(result).Should().Be("Filter array, DecodeParms dictionary.");
        }

        [Fact]
        public void Decode_treats_null_object_decode_parms_as_absent()
        {
            var data = Encode("DecodeParms is a null object.");

            var result = Filtering.Decode(data, new PdfName("/FlateDecode"), PdfNull.Value);

            Text(result).Should().Be("DecodeParms is a null object.");
        }

        /// <summary>
        /// A /Filter entry that is neither a name nor an array is broken. The data is returned
        /// unmodified so that the caller can decide what to do with the stream.
        /// </summary>
        [Fact]
        public void Decode_returns_data_unmodified_for_broken_filter_entry()
        {
            var data = Encoding.ASCII.GetBytes("Not really filtered.");

            var result = Filtering.Decode(data, PdfNull.Value, null);

            result.Should().Equal(data);
        }

        static byte[] Encode(string text)
            => Filtering.FlateDecode.Encode(Encoding.ASCII.GetBytes(text));

        static string Text(byte[] data)
            => Encoding.ASCII.GetString(data);
    }
}
