// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using PdfSharp.Pdf.Advanced;

namespace PdfSharp.Pdf.IO
{
    partial class Parser
    {
        /// <summary>
        /// An indirect object definition found in the file.
        /// </summary>
        readonly struct ObjectDefinition
        {
            public ObjectDefinition(int generation, SizeType position)
            {
                Generation = generation;
                Position = position;
            }

            public int Generation { get; }

            public SizeType Position { get; }
        }

        /// <summary>
        /// A '&lt;number&gt; &lt;generation&gt; obj' definition. The leading character is matched to
        /// make sure the number is a token of its own and not the tail of a longer number.
        /// </summary>
        static readonly Regex ObjectDefinitionPattern =
            new(@"(?:\A|[^0-9])(\d{1,10})[\x00\t\n\f\r ]+(\d{1,5})[\x00\t\n\f\r ]+obj\b", RegexOptions.Compiled);

        /// <summary>
        /// A direct '/Length' entry. The indirect form '/Length 5 0 R' cannot be resolved before the
        /// objects are read and is therefore not matched.
        /// </summary>
        static readonly Regex DirectLengthPattern =
            new(@"/Length[\x00\t\n\f\r ]+(\d{1,10})(?![\x00\t\n\f\r ]+\d+[\x00\t\n\f\r ]+R)", RegexOptions.Compiled);

        /// <summary>The number of characters searched backwards for the '/Length' of a stream.</summary>
        const int StreamDictionaryLookBack = 1024;

        /// <summary>
        /// The largest file a reconstruction is attempted for. Rebuilding materializes the whole
        /// file as a string, so a 32-bit process must not be pushed into an OutOfMemoryException
        /// while trying to be helpful.
        /// </summary>
        const int MaxRecoverableFileSize = 256 * 1024 * 1024;

        /// <summary>
        /// Rebuilds the cross-reference table from the indirect object definitions found in the file
        /// and returns the trailer belonging to it. Returns <c>null</c> if the file does not provide
        /// what a reconstruction needs.
        /// </summary>
        /// <param name="xrefTable">The cross-reference table to fill. Existing entries are replaced.</param>
        /// <remarks>
        /// Some producer apps rewrite parts of a PDF file without adjusting 'startxref', the offsets in
        /// the cross-reference table, and the '/Length' entries of the streams they changed. The objects
        /// themselves stay intact in such a file and can be located by their
        /// '&lt;number&gt; &lt;generation&gt; obj' definitions, which is what this method does. Wrong
        /// stream lengths are corrected by the regular reading process afterwards.
        /// <para>
        /// Objects residing in object streams cannot be found this way, because they carry no definition
        /// of their own. Files without a trailer keyword - those using cross-reference streams - are
        /// therefore not recovered at all: their catalog is usually compressed, and a document missing
        /// all compressed objects is worse than a clear error message.
        /// </para>
        /// </remarks>
        internal PdfTrailer? TryRecoverCrossReferenceTable(PdfCrossReferenceTable xrefTable)
        {
            // The whole file is inspected as one string, which costs about three times its size in
            // memory. Refuse the ones where that is the bigger problem than the unreadable table.
            if (_lexer.PdfLength > MaxRecoverableFileSize)
            {
                _logger.LogError("A file of {Length} bytes is too large to rebuild its cross-reference table.", _lexer.PdfLength);
                return null;
            }

            var file = _lexer.RandomReadRawString(0, (int)_lexer.PdfLength);
            var streams = FindStreamDataRanges(file);

            var trailerPosition = LastKeywordOutsideStreams(file, streams, "trailer");
            if (trailerPosition < 0)
            {
                _logger.LogError("The file has no trailer keyword, so its cross-reference table cannot be rebuilt.");
                return null;
            }

            // Objects inside an object stream carry no definition of their own and would be lost
            // without notice, so such a file is left to report its original problem. This also
            // covers a hybrid-reference file, whose classic trailer alone does not describe it.
            if (LastKeywordOutsideStreams(file, streams, "/ObjStm") >= 0)
            {
                _logger.LogError("The file holds object streams, whose objects cannot be located. " +
                                 "Its cross-reference table cannot be rebuilt.");
                return null;
            }

            var definitions = FindObjectDefinitions(file, streams);
            if (definitions.Count == 0)
            {
                _logger.LogError("The file has no indirect object definitions, so its cross-reference table cannot be rebuilt.");
                return null;
            }

            foreach (var definition in definitions)
            {
                var objectID = new PdfObjectID(definition.Key, definition.Value.Generation);
                var obsolete = xrefTable[objectID];
                if (obsolete != null)
                    xrefTable.Remove(obsolete);
                xrefTable.Add(PdfReference.CreateForObjectID(objectID, definition.Value.Position));
            }

            var trailer = ReadTrailerDictionaryAt(trailerPosition);
            if (trailer == null)
                return null;

            // The rebuilt table covers the whole file, so there is no previous section to follow.
            trailer.Elements.Remove(PdfTrailer.Keys.Prev);
            trailer.Elements.Remove(PdfTrailer.Keys.XRefStm);
            trailer.Elements.SetInteger(PdfTrailer.Keys.Size, xrefTable.MaxObjectNumber + 1);

            _logger.LogWarning("Rebuilt the cross-reference table from {Count} object definitions found in the file.", definitions.Count);
            return trailer;
        }

        /// <summary>
        /// Removes everything a failed attempt to read the cross-reference table left behind.
        /// </summary>
        void ResetCrossReferenceInformation()
        {
            foreach (var iref in _document.IrefTable.AllReferences)
                _document.IrefTable.Remove(iref);
            _document.IrefTable.MaxObjectNumber = 0;
            _document.Trailer = null!;
        }

        /// <summary>
        /// Reads the trailer dictionary that starts behind the trailer keyword at the specified
        /// position. Returns <c>null</c> if it holds no '/Root'.
        /// </summary>
        PdfTrailer? ReadTrailerDictionaryAt(SizeType position)
        {
            _lexer.Position = position + "trailer".Length;
            var trailer = new PdfTrailer(_document);
            ReadSymbol(Symbol.BeginDictionary);
            ReadDictionary(trailer, false);

            if (trailer.Elements.ContainsKey(PdfTrailer.Keys.Root))
                return trailer;

            _logger.LogError("The trailer of the file holds no '/Root', so its cross-reference table cannot be rebuilt.");
            return null;
        }

        /// <summary>
        /// Collects the position of every indirect object definition, keyed by object number. A later
        /// definition wins, as it does for an incrementally updated file.
        /// </summary>
        static Dictionary<int, ObjectDefinition> FindObjectDefinitions(string file, List<KeyValuePair<int, int>> streams)
        {
            var definitions = new Dictionary<int, ObjectDefinition>();
            var stream = 0;

            foreach (Match match in ObjectDefinitionPattern.Matches(file))
            {
                var position = match.Groups[1].Index;
                // A definition inside stream data is payload, not an object.
                if (IsInsideStreamData(streams, position, ref stream))
                    continue;

                if (!Int32.TryParse(match.Groups[1].Value, out var number) ||
                    !Int32.TryParse(match.Groups[2].Value, out var generation))
                    continue;

                definitions[number] = new ObjectDefinition(generation, position);
            }

            return definitions;
        }

        /// <summary>
        /// Returns the position of the last occurrence of the keyword outside stream data, or -1.
        /// </summary>
        static int LastKeywordOutsideStreams(string file, List<KeyValuePair<int, int>> streams, string keyword)
        {
            var found = -1;
            var stream = 0;
            var search = 0;

            while (true)
            {
                var position = file.IndexOf(keyword, search, StringComparison.Ordinal);
                if (position < 0)
                    return found;
                search = position + keyword.Length;

                if (!IsInsideStreamData(streams, position, ref stream))
                    found = position;
            }
        }

        /// <summary>
        /// Determines the data range of every stream in the file as pairs of start and end position,
        /// in ascending order.
        /// </summary>
        /// <remarks>
        /// The declared '/Length' is the only reliable end of a stream, because encoded data may as well
        /// contain the bytes 'endstream'. It is used whenever it is a direct entry and points at the
        /// endstream keyword; only if that fails is the first occurrence of the keyword taken. That
        /// keeps a healthy stream out of the search even when its data mentions the keyword.
        /// </remarks>
        static List<KeyValuePair<int, int>> FindStreamDataRanges(string file)
        {
            var ranges = new List<KeyValuePair<int, int>>();
            var search = 0;

            while (true)
            {
                var keyword = file.IndexOf("stream", search, StringComparison.Ordinal);
                if (keyword < 0)
                    return ranges;

                if (keyword >= 3 && String.CompareOrdinal(file, keyword - 3, "end", 0, 3) == 0)
                {
                    search = keyword + "stream".Length;
                    continue;
                }

                var start = keyword + "stream".Length;
                if (start < file.Length && file[start] == Chars.CR)
                    start++;
                if (start < file.Length && file[start] == Chars.LF)
                    start++;

                var declared = DeclaredStreamLength(file, keyword);
                var end = declared >= 0 && StartsEndStreamKeyword(file, start + declared)
                    ? start + declared
                    : file.IndexOf("endstream", start, StringComparison.Ordinal);
                if (end < 0)
                    return ranges;

                ranges.Add(new KeyValuePair<int, int>(start, end));
                search = end + "endstream".Length;
            }
        }

        /// <summary>
        /// Returns the direct '/Length' of the stream whose keyword is at the specified position, or -1.
        /// </summary>
        static int DeclaredStreamLength(string file, int keyword)
        {
            // The entry belongs to the dictionary immediately in front of the keyword.
            var from = Math.Max(0, keyword - StreamDictionaryLookBack);
            var head = file.Substring(from, keyword - from);

            Match? last = null;
            foreach (Match match in DirectLengthPattern.Matches(head))
                last = match;

            return last != null && Int32.TryParse(last.Groups[1].Value, out var length) ? length : -1;
        }

        /// <summary>
        /// Reports whether the endstream keyword follows at the specified position, an end-of-line
        /// marker in between being allowed.
        /// </summary>
        static bool StartsEndStreamKeyword(string file, int position)
        {
            if (position < 0 || position > file.Length)
                return false;

            if (position < file.Length && file[position] == Chars.CR)
                position++;
            if (position < file.Length && file[position] == Chars.LF)
                position++;

            return position + 9 <= file.Length && String.CompareOrdinal(file, position, "endstream", 0, 9) == 0;
        }

        /// <summary>
        /// Reports whether the position lies within stream data. The ranges are ascending and so are
        /// the positions asked for, so the index of the range last looked at is carried along.
        /// </summary>
        static bool IsInsideStreamData(List<KeyValuePair<int, int>> ranges, int position, ref int index)
        {
            while (index < ranges.Count && ranges[index].Value <= position)
                index++;

            return index < ranges.Count && position >= ranges[index].Key;
        }
    }
}
