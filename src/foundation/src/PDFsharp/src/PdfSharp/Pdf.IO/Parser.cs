// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using Microsoft.Extensions.Logging;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Security;

namespace PdfSharp.Pdf.IO
{
    /*
       Direct and indirect objects:

       * If a primitive object (boolean, integer, number, date, string, rectangle etc.) is referenced indirectly,
         the parser reads this object immediately and consumes the indirection.

       * If a compound object (dictionary, array etc.) is referenced indirectly, a PdfReference object
         is returned.

       * If a compound object is a direct object, no PdfReference is created and the object is
         parsed immediately.

       * A reference to a non-existing object is specified as legal, therefore null is returned.
    */

    /// <summary>
    /// Provides the functionality to parse PDF documents.
    /// </summary>
    sealed partial class Parser
    {
        /// <summary>
        /// Constructs a parser for a document.
        /// </summary>
        public Parser(PdfDocument document, PdfReaderOptions options, ILogger? logger)
        {
            _document = document;
            _options = options;
            _lexer = document.Lexer ?? throw new ArgumentNullException(nameof(document), "Lexer not defined.");
            _documentParser = this;
            _logger = logger ?? PdfSharpLogHost.PdfReadingLogger;
        }

        /// <summary>
        /// Constructs a parser for an ObjectStream.
        /// </summary>
        public Parser(PdfDocument document, Stream objectStream, Parser documentParser)
        {
            _document = document!; // NRT HACK_OLD
            _options = documentParser._options;
            _lexer = new Lexer(objectStream, documentParser._logger);
            _documentParser = documentParser;
            _logger = documentParser._logger ?? PdfSharpLogHost.PdfReadingLogger;
        }

        /// <summary>
        /// Sets PDF input stream position to the specified object.
        /// </summary>
        /// <param name="objectID">The ID of the object to move.</param>
        /// <param name="suppressObjectOrderExceptions">Suppresses exceptions that may be caused by not yet available objects.</param>
        public SizeType MoveToObject(PdfObjectID objectID, SuppressExceptions? suppressObjectOrderExceptions)
        {
            SizeType? position = _document.IrefTable[objectID]?.Position;
            if (!position.HasValue)
            {
                SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw new AggregateException($"Invalid object ID {objectID}."));
                return -1;
            }
            if (position < 0)
            {
                SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw new AggregateException($"Invalid position {position} for object ID {objectID}."));
                return -1;
            }

            return _lexer.Position = position.Value;
        }

#if true_
        // Experimental code
        // * no stack trace, maybe location ID, ??
        // * cleaner code
        /*public*/
        (SizeType Size, ParserError? ParserError) MoveToObject(PdfObjectID objectID/*, SuppressExceptions? suppressObjectOrderExceptions*/)
        {
            SizeType? position = _document.IrefTable[objectID]?.Position;
            if (!position.HasValue)
            {
                //SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw new AggregateException($"Invalid object ID {objectID}."));
                //return -1;
                return (-1, new ParserError(123, "some text"));
            }
            if (position < 0)
            {
                //SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw new AggregateException($"Invalid position {position} for object ID {objectID}."));
                //return -1;
                return (-1, new ParserError(123, "some other text"));
            }

            //return _lexer.Position = position.Value;
            return (position.Value, null);
        }
#endif

        /// <summary>
        /// Gets the current symbol from the underlying lexer.
        /// </summary>
        public Symbol Symbol => _lexer.Symbol;

        public PdfObjectID ReadObjectNumber(SizeType position)
        {
            _lexer.Position = position;
            int objectNumber = ReadInteger();
            int generationNumber = ReadInteger();
            return new(objectNumber, generationNumber);
        }

        /// <summary>
        /// Internal function to read PDF object from input stream.
        /// </summary>
        /// <param name="pdfObject">Either the instance of a derived type or null. If it is null
        /// an appropriate object is created.</param>
        /// <param name="objectID">The address of the object.</param>
        /// <param name="includeReferences">If true, specifies that all indirect objects
        /// are included recursively.</param>
        /// <param name="fromObjectStream">If true, the object is parsed from an object stream.</param>
        /// <param name="suppressObjectOrderExceptions">Suppresses exceptions that may be caused by not yet available objects.</param>
        PdfObject ReadObjectInternal(PdfObject? pdfObject, PdfObjectID objectID, bool includeReferences, bool fromObjectStream, SuppressExceptions? suppressObjectOrderExceptions)
        {
#if DEBUG_
            //Debug.WriteLine("ReadObject: " + objectID);
            if (objectID.ObjectNumber == 671)
                _ = typeof(int);
#endif
            int objectNumber = objectID.ObjectNumber;
            int generationNumber = objectID.GenerationNumber;
            if (!fromObjectStream)
            {
                // Reading from 'classical' object.
                MoveToObject(objectID, suppressObjectOrderExceptions);
                if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                    return null!;

                objectNumber = ReadInteger();
                generationNumber = ReadInteger();
            }
            else
            {
                // Reading from ObjectStream.
                var iref = _document.IrefTable[objectID];
                if (iref != null)
                {
                    // Attempt to read an object that was already registered. Keep the former object.
                    // This only happens with corrupt PDF files that have duplicate IDs.
                    if (iref.Value != null!)
                    {
                        PdfSharpLogHost.Logger.LogWarning("Another instance of object {iref} was found. Using previously encountered object instead.", iref);
                        // Attempt to read an object that was already read. Keep the former object.
                        return iref.Value;
                    }

                    if (iref.Position >= 0)
                    {
                        PdfSharpLogHost.Logger.LogWarning("Another instance of object {iref} was found. Keeping reference to previously encountered object.", iref);
                        // The object ID was already found, but the object was not read yet.
                        // We ignore the object in the object stream and return a dummy object.
                        // Better: Do not call this method in the first place.
                        var dummy = new PdfArray
                        {
                            Reference = iref
                        };
                        return dummy; // Return a dummy object. The object is not used, but Reference must not be empty.
                    }
                }
            }

#if DEBUG
            // The following assertion sometime failed (see below)
            //Debug.Assert(objectID == new PdfObjectID(objectNumber, generationNumber));
            if (fromObjectStream is false && objectID != new PdfObjectID(objectNumber, generationNumber))
            {
                // Investigate if this happens. Please send us the PDF file for analysing it (issues (at) pdfsharp.net).
                PdfSharpLogHost.Logger.LogError("Something happened in an object stream that is not expected but can be ignored.");
                // A special kind of bug? Or is this an undocumented PDF feature?
                // PDF4NET 2.6 provides a sample called 'Unicode', which produces a file 'unicode.pdf'
                // The iref table of this file contains the following entries:
                //    iref
                //    0 148
                //    0000000000 65535 f 
                //    0000000015 00000 n 
                //    0000000346 00000 n 
                //    ....
                //    0000083236 00000 n 
                //    0000083045 00000 n 
                //    0000083045 00000 n 
                //    0000083045 00000 n 
                //    0000083045 00000 n 
                //    0000080334 00000 n 
                //    ....
                // Object 84, 85, 86, and 87 maps to the same dictionary, but all PDF readers I tested
                // ignores this mismatch! The following assertion failed about 50 times with this file.
#if true_
                string message = String.Format("xref entry {0} {1} maps to object {2} {3}.",
                    objectID.ObjectNumber, objectID.GenerationNumber, objectNumber, generationNumber);
                Debug.Assert(false, message);
#endif
            }
#endif
            // Always use object ID from iref table (see above).
            objectNumber = objectID.ObjectNumber;
            generationNumber = objectID.GenerationNumber;
#if true_
            Debug.WriteLine(String.Format("obj: {0} {1}", objectNumber, generationNumber));
#endif
            if (fromObjectStream is false)
                ReadSymbol(Symbol.Obj);

            bool checkForStream = false; // Set true if parsing dictionary.
            var symbol = ScanNextToken();
            switch (symbol)
            {
                case Symbol.BeginArray:
                    {
                        PdfArray array;
                        if (pdfObject == null)
                            array = new PdfArray(_document);
                        else
                            array = (PdfArray)pdfObject;

                        pdfObject = ReadArray(array, includeReferences);
                        pdfObject.SetObjectID(objectNumber, generationNumber);
                    }
                    break;

                case Symbol.BeginDictionary:
                    {
                        PdfDictionary dict;
                        if (pdfObject == null)
                            dict = new PdfDictionary(_document);
                        else
                            dict = (PdfDictionary)pdfObject;
                        checkForStream = true;
                        pdfObject = ReadDictionary(dict, includeReferences);
                        pdfObject.SetObjectID(objectNumber, generationNumber);
                    }
                    break;

                case Symbol.Null:
                    pdfObject = new PdfNullObject(_document, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                // Empty object. Invalid PDF, but we need to handle it. Treat as null object.
                case Symbol.EndObj:  // #INVALID_PDF
                    pdfObject = new PdfNullObject(_document, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    return pdfObject;

                case Symbol.Boolean:
                    pdfObject = new PdfBooleanObject(_document, String.Compare(_lexer.Token, Boolean.TrueString, StringComparison.OrdinalIgnoreCase) == 0, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.Integer:
                    pdfObject = new PdfIntegerObject(_document, _lexer.TokenToInteger, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.LongInteger:
                    pdfObject = new PdfLongIntegerObject(_document, _lexer.TokenToLongInteger, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.Real:
                    pdfObject = new PdfRealObject(_document, _lexer.TokenToReal, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.String:
                    pdfObject = new PdfStringObject(_document, _lexer.Token, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.HexString:  // #HEX_STRING_FIX DELETE
                    pdfObject = new PdfStringObject(_document, _lexer.Token, false) { HexLiteral = true };
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.Name:
                    pdfObject = new PdfNameObject(_document, _lexer.Token, false);
                    pdfObject.SetObjectID(objectNumber, generationNumber);
                    if (!fromObjectStream)
                        ReadSymbol(Symbol.EndObj);
                    return pdfObject;

                case Symbol.Keyword:
                    // Should not come here anymore.
                    ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "", _lexer.DumpNeighborhoodOfPosition());
                    break;

                default:
                    // Should not come here anymore.
                    ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "", _lexer.DumpNeighborhoodOfPosition());
                    break;
            }
            symbol = ScanNextToken();
            if (symbol == Symbol.BeginStream)
            {
#if DEBUG
                if (objectID.ObjectNumber == 60)
                    _ = typeof(int);
#endif
                // Only dictionaries can have a stream.
                if (pdfObject is not PdfDictionary dict)
                    throw new InvalidOperationException(); // #INVALID_PDF TODO_OLD
                Debug.Assert(checkForStream, "Unexpected stream...");

                ReadDictionaryStream(dict, suppressObjectOrderExceptions);
                if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                    return null!;

                // Should scan 'endobj'.
                symbol = ScanNextToken();
            }
            if (fromObjectStream is false && symbol != Symbol.EndObj)
                ParserDiagnostics.ThrowParserException(PsMsgs.UnexpectedToken(_lexer.Token));
            return pdfObject ?? NRT.ThrowOnNull<PdfObject>();
        }

        /// <summary>
        /// Reads the content of a stream between 'stream' and 'endstream'.
        /// Because Acrobat is very tolerant with the crap some producer apps crank out,
        /// it is more work than expected in the first place.<br/>
        /// Reference:     3.2.7  Stream Objects / Page 60
        /// Reference 2.0: 7.3.8  Stream objects / Page 31
        /// </summary>
        /// <param name="dict"></param>
        /// <param name="suppressObjectOrderExceptions">Suppresses exceptions that may be caused by not yet available objects.</param>
        void ReadDictionaryStream(PdfDictionary dict, SuppressExceptions? suppressObjectOrderExceptions)
        {
#if TESTCODE
            if (dict.ObjectID.ObjectNumber == 30)
                _ = typeof(int);
#endif
            // Step 1: We have parsed 'stream' and find position where
            // the content really starts.
            var startPosition = _lexer.FindStreamStartPosition(dict.ObjectID);
            Debug.Assert(startPosition == _lexer.Position);

            // Step 2: We try to get the length of the stream.        //read the content based /Length entry.
            int streamLength = GetStreamLength(dict, suppressObjectOrderExceptions);
            if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                return;
            // TODO_OLD What to do if startPosition + streamLength is larger than length of stream? => Better not show "Please send us your PDF file" but another error message.
            int retryCount = 0;
        RetryReadStream:
            // Step 3: We try to read the stream content.
            // Maybe we have to re-read it in case 'endstream' was not at the
            // right place after reading with the length value coming from /Length.
            var bytes = _lexer.ScanStream(startPosition, streamLength, out var readBytes);
            var stream = new PdfDictionary.PdfStream(bytes, dict);
            dict.Stream = stream;
#if DEBUG_  // Check it with Notepad++ directly in PDF file.
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (bytes is not null && bytes.Length > 0)
            {
                var info = Invariant(
                    $"Stream of '{dict.ObjectID}': start={startPosition}, end={startPosition + streamLength}, length={streamLength}, first char='{(char)bytes[0]}'-0x{bytes[0]:X2}, last char='{(char)bytes[^1]}'-0x{bytes[^1]:X2}");
                _logger.LogDebug(info);
            }
            else
            {
                var info = Invariant(
                    $"Stream of '{dict.ObjectID}': start={startPosition}, end={startPosition + streamLength}, length={streamLength}");
                _logger.LogDebug(info);
            }
#endif
            // Step 4: We try to read the 'endstream' keyword.
            // Maybe we have to re-read the content.
            if (streamLength > readBytes)
                streamLength = readBytes;
            if (!TryReadEndStream(dict, startPosition, ref streamLength, suppressObjectOrderExceptions))
            {
                if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                    return;

                if (retryCount != 0)
                {
                    throw new InvalidOperationException(
                        "Should not happen. Correcting stream length failed twice. There may be a bug in DetermineStreamLength. " +
                        $"If you think this is a bug in PDFsharp, please visit {UrlLiterals.LinkToCannotOpenPdfFile} for further information.");
                }
                retryCount++;
                _lexer.Position = startPosition;
                goto RetryReadStream;
            }
            // When we come here 'endstream' was successfully parsed and the logical position is behind it.
        }

        /// <summary>
        /// Read stream length from /Length entry of the dictionary.
        /// But beware, /Length may be an indirect object. Furthermore, it can be an
        /// indirect object located in an object stream that was not yet parsed.
        /// And though /Length is a required entry in a stream dictionary, some
        /// PDF file miss it anyway in some dictionaries.
        /// In this case, we look for '\nendstream' backwards form the beginning
        /// of the object immediately behind this object or, in case this object itself
        /// is the last one in the PDF file, we start searching from the end of the whole file.
        /// </summary>
        int GetStreamLength(PdfDictionary dict, SuppressExceptions? suppressObjectOrderExceptions)
        {
            if (dict.Elements.HasValue("/F"))
                throw new NotImplementedException("File streams are not yet implemented.");
#if TEST_CODE_
            // By uncommenting this and the label below,
            // we simulate stream dictionaries without \Length entry.

            // If the PDF file uses xref streams there is no directory of the objects before at least
            // the first xref stream object was read. That means we cannot determine the object behind
            // this object. We can assume that the stream is zipped and search forward for 'endstream'.
            // But because this is only self-test code, we use regular processing if we want to get
            // the length of a xref stream.
            // Creating object streams requires a sophisticated producer apps. For such apps it is very
            // unlikely that they produce ill formatted stream objects.
            // When the stream length is determined by the position of 'endstream' all trailing
            // CR and LF characters are considered to be part of the stream. In case the stream is 
            // encrypted decryption will fail.
            if (dict is not PdfCrossReferenceStream && dict.Owner.SecuritySettings.IsEncrypted is false)
                goto TestStreamWithoutLengthEntry;
            Debug.Assert(dict.Elements["/Type"]?.ToString() == "/XRef");
#endif
            // Most common case first: Length is a direct integer.
            var lengthItem = dict.Elements["/Length"];
            if (lengthItem is PdfInteger pdfInteger)
            {
                Debug.Assert(Convert.ToInt32(lengthItem) == pdfInteger.Value);
                return pdfInteger.Value;
            }

            // Is /Length an indirect object?
            if (lengthItem is PdfReference reference)
            {
                PdfObject lengthObject;
                if (reference.Position == -1 && reference.Value != null!)
                {
                    // If somebody came here, please send us your PDF file so that we can fix it (issues (at) pdfsharp.net).
                    if (reference.Value is not PdfIntegerObject pdfIntegerObject)
                    {
                        SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw TH.ObjectNotAvailableException_CannotRetrieveStreamLength(_lexer.Position));
                        return -1;
                    }

                    lengthObject = pdfIntegerObject;
                }
                else
                {
                    // OMG: The length of a stream is an indirect object in another dictionary that is not yet read.
                    // And this other dictionary can be wrapped in an object stream.
                    // Makes no sense at all, but some producer apps do it this way.
                    var state = SaveState();
                    try
                    {
                        lengthObject = ReadIndirectObject(reference, suppressObjectOrderExceptions);
                        if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                            return -1;
                    }
                    catch (Exception ex)
                    {
                        // If somebody came here, please send us your PDF file so that we can fix it (issues (at) pdfsharp.net).
                        throw TH.ObjectNotAvailableException_CannotRetrieveStreamLength(_lexer.Position, ex);
                    }
                    RestoreState(state);
                }

                int length = ((PdfIntegerObject)lengthObject).Value;
                // Reset Length to a direct object.
                dict.Elements["/Length"] = new PdfInteger(length);
                return length;
            }

            // The dictionary obviously has not even the required /Length entry 🤯.
            PdfSharpLogHost.Logger.LogError("Object '{Object}' has no valid /Length entry. Try to determine stream length by looking for 'endstream'.",
                dict.ObjectID.ToString());
#if TEST_CODE_
            TestStreamWithoutLengthEntry:
#endif
            // Try to determine an upper limit of the stream length.
            var behindPosition = _document.IrefTable.GetPositionOfObjectBehind(dict, _lexer.Position);

            // The current logical stream position must be the start of the stream content.
            var streamStart = _lexer.Position;
            int searchLength;

            if (behindPosition != -1)
            {
                // Read up to next object.
                searchLength = (int)(behindPosition - streamStart);
            }
            else
            {
                // Object is obviously last object, so read up to end of file stream.
                searchLength = (int)(_lexer.PdfLength - streamStart);
            }

            var lenStream = _lexer.DetermineStreamLength(streamStart, searchLength, suppressObjectOrderExceptions);
            if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                return -1;

            PdfSharpLogHost.Logger.LogInformation("Determined stream length of object '{Object}' is {StreamLength}.",
                dict.ObjectID, lenStream);

            // Give stream a direct Length entry.
            dict.Elements["/Length"] = new PdfInteger(lenStream);

            return lenStream;
        }

        /// <summary>
        /// Try to read 'endstream' after reading the stream content. Sometimes the Length is not exact
        /// and ReadSymbol fails. In this case we search the token 'endstream' in the
        /// neighborhood where Length points.
        /// </summary>
        bool TryReadEndStream(PdfDictionary dict, SizeType streamStart, ref int streamLength, SuppressExceptions? suppressObjectOrderExceptions)
        {
#if DEBUG
            if (dict.ObjectNumber == 30)
                _ = typeof(int);
#endif
            // If PDF is well-formed, TryScanEndStreamSymbol will succeed.
            if (_lexer.TryScanEndStreamSymbol())
                return true;

            // #INVALID_PDF
            _endStreamNotFoundCounter++;
            PdfSharpLogHost.Logger.LogError(
                "Failed to read 'endstream' in object '{ObjectID}' immediately behind the end of the stream. (counter: {Counter})",
                dict.ObjectID, _endStreamNotFoundCounter);

            // Try find 'endstream' manually.
            var oldLength = streamLength;
            //_lexer.DetermineStreamLength(dict.Reference!.Position, streamLength - length, ref streamLength);

#if true
            // The reported length is wrong, so search the whole range this stream can possibly
            // occupy: up to the object behind it, or up to the end of the file. This is the same
            // upper limit that GetStreamLength uses for a stream without a '/Length' entry.
            // A window of a few bytes would miss a stream that a producer app has grown without
            // adjusting the entry.
            var behindPosition = _document.IrefTable.GetPositionOfObjectBehind(dict, streamStart);
            var limit = behindPosition != -1 ? behindPosition : _lexer.PdfLength;
            var scanWindow = (int)(limit - streamStart);
            if (scanWindow <= 0)
            {
                // No object behind this one that we know of. We're close to the EOF, so casting to int is OK here.
                scanWindow = (int)(_lexer.PdfLength - streamStart);
            }
#else
// DELETE 2026-12-31
            // Try to read 20 extra bytes in case reported stream length is too small.
            int scanWindow = streamLength + 20;
            // Make sure we do not try to read beyond EOF.
            if (streamStart + scanWindow > _lexer.PdfLength)
            {
                // We're close to the EOF, so casting to int is OK here.
                scanWindow = (int)(_lexer.PdfLength - streamStart);
                Debug.Assert(scanWindow >= oldLength);
            }
#endif

            streamLength = _lexer.DetermineStreamLength(streamStart, scanWindow, suppressObjectOrderExceptions);
            if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                return false;
#if DEBUG
            if (streamLength == oldLength)
                _ = typeof(int);
#endif
            Debug.Assert(streamLength != oldLength, "In this case we should not come here.");
            PdfSharpLogHost.Logger.LogInformation(
                "Stream length of object '{ObjectID}' corrected from {OldLength} to {CorrectLength}.",
                dict.ObjectID, oldLength, streamLength);

            // Give stream the correct Length entry based on position of 'endstream'.
            dict.Elements["/Length"] = new PdfInteger(streamLength);
            return false;
        }

        public PdfArray ReadArray(PdfArray array, bool includeReferences)
        {
            Debug.Assert(Symbol == Symbol.BeginArray);

            if (array == null!)
                array = new(_document);

            var items = ParseObject(Symbol.EndArray);
            var count = items.Count;
            for (int idx = 0; idx < count; idx++)
            {
                var val = items[idx];
                if (includeReferences && val is PdfReference reference)
                {
                    // Use ReadReference from _documentParser, to include all references from the whole document
                    // not only from the current object stream.
                    val = _documentParser.ReadReference(reference, true);
                }
                array.Elements.Add(val);
            }
            return array;
        }
#if DEBUG_
        static int ReadDictionaryCounter;
#endif

        internal PdfDictionary ReadDictionary(PdfDictionary? dict, bool includeReferences)
        {
            Debug.Assert(Symbol == Symbol.BeginDictionary);
#if DEBUG_
            var xxx = _lexer.GetNeighborhoodOfCurrentPosition();
            var yyy = _lexer.GetNeighborhoodOfCurrentPosition(true);
#endif

#if DEBUG_
            ReadDictionaryCounter++;
            Debug.WriteLine(ReadDictionaryCounter.ToString());
            if (ReadDictionaryCounter == 101)
                _ = typeof(int);
#endif
#if DEBUG
            if (dict == null)
                _ = typeof(int);
#endif
            dict ??= new PdfDictionary(_document);
            DictionaryMeta meta = dict.Meta;

            var items = ParseObject(Symbol.EndDictionary);
            int count = items.Count;
            if (count % 2 != 0)
                ParserDiagnostics.ThrowParserException(
                    "A PDF dictionary contains an odd number of PDF objects. " +
                    "PDF expects pairs of names and values.");

            for (int idx = 0; idx < count; idx += 2)
            {
                var val = items[idx];
                if (val is not PdfName)
                {
                    if (_options.DictionaryKeyNotAName == PdfReaderProblemBehavior.ThrowException)
                    ParserDiagnostics.ThrowParserException("Name expected."); // TODO_OLD L10N using PsMsgs

                    if (_options.DictionaryKeyNotAName == PdfReaderProblemBehavior.LogInformation ||
                        _options.DictionaryKeyNotAName == PdfReaderProblemBehavior.LogWarning ||
                        _options.DictionaryKeyNotAName == PdfReaderProblemBehavior.LogError)
                    {
                        switch (_options.DictionaryKeyNotAName)
                        {
                            case PdfReaderProblemBehavior.LogInformation:
                                _logger.LogInformation("A PDF Name object was expected, but {stringValue} was found.", val.ToString());
                                break;

                            case PdfReaderProblemBehavior.LogWarning:
                                _logger.LogWarning("A PDF Name object was expected, but {stringValue} was found.", val.ToString());
                                break;

                            case PdfReaderProblemBehavior.LogError:
                                _logger.LogError("A PDF Name object was expected, but {stringValue} was found.", val.ToString());
                                break;
                        }
                    }

                    string str = val switch
                    {
                        PdfString stringValue => stringValue.Value,
                        PdfInteger intValue => intValue.ToString(),
                        PdfLongInteger intValue => intValue.ToString(),
                        _ => Fail()
                    };

                    string Fail()
                    {
                        ParserDiagnostics.ThrowParserException("Name expected.");
                        return null;
                    }

                    val = PdfName.FromString(str);
                }

                string key = val.ToString() ?? NRT.ThrowOnNull<string>();
                val = items[idx + 1];
                if (includeReferences && val is PdfReference reference)
                {
                    // ReadReference() has to be always called for the document, even if called from ObjectStream parser.
                    val = _documentParser.ReadReference(reference, true);
                }

                dict.Elements[key] = val;
            }
            return dict;
        }

#if DEBUG_
        static int ParseObjectCounter;
#endif

        /// <summary>
        /// Parses whatever comes until the specified stop symbol is reached.
        /// </summary>
        List<PdfItem> ParseObject(Symbol stopSymbol)
        {
#if DEBUG_
            ParseObjectCounter++;
            Debug.WriteLine(ParseObjectCounter.ToString());
            if (ParseObjectCounter == 178)
                _ = typeof(int);
#endif
            var items = new List<PdfItem>();
            Symbol symbol;
            while ((symbol = ScanNextToken(true)) != Symbol.Eof)
            {
                if (symbol == stopSymbol)
                    return items;

                switch (symbol)
                {
                    case Symbol.Comment:
                        // Ignore comments.
                        break;

                    case Symbol.Null:
                        items.Add(PdfNull.Value);
                        break;

                    case Symbol.Boolean:
                        items.Add(new PdfBoolean(_lexer.TokenToBoolean));
                        break;

                    case Symbol.Integer:
                        items.Add(new PdfInteger(_lexer.TokenToInteger));
                        break;

                    case Symbol.LongInteger:
                        items.Add(new PdfLongInteger(_lexer.TokenToLongInteger));
                        break;

                    case Symbol.Real:
                        items.Add(new PdfReal(_lexer.TokenToReal));
                        break;

                    case Symbol.String:
                        items.Add(new PdfString(_lexer.Token, PdfStringFlags.RawEncoding));
                        break;

                    case Symbol.HexString:
                        items.Add(new PdfString(_lexer.Token, true));  // #HEX_STRING_FIX DELETE
                        break;

                    case Symbol.Name:
                        items.Add(new PdfName(_lexer.Token));
                        break;

#if DEBUG
                    case Symbol.R:
                        Debug.Assert(false, "Must not come here anymore");
                        break;
#endif

                    case Symbol.ObjRef:
                        {
                            (int objectNumber, int generationNumber) = _lexer.TokenToObjectID;
                            var objectID = new PdfObjectID(objectNumber, generationNumber);

                            var iref = _document.IrefTable[objectID];
                            if (iref == null)
                            {
                                // If a document has more than one PdfXRefTable it is possible that the first trailer has
                                // indirect references to objects whose iref entry is not yet read in.
                                if (_document.IrefTable.IsUnderConstruction)
                                {
                                    // XRefTable not complete when trailer is read. Create temporary irefs that are
                                    // removed later in PdfTrailer.Finish().
                                    iref = PdfReference.CreateForObjectID(objectID, 0);
                                    items.Add(iref);
                                }
                                else
                                {
                                    // PDF Reference 2.0 section 7.3.10:
                                    // An indirect reference to an undefined object shall not be considered an error by a PDF processor;
                                    // it shall be treated as a reference to the null object.
                                    items.Add(PdfNull.Value);
                                }
                            }
                            else
                                items.Add(iref);
                            break;
                        }

                    case Symbol.BeginArray:
                        var array = new PdfArray(_document);
                        ReadArray(array, false);
                        items.Add(array);
                        break;

                    case Symbol.BeginDictionary:
                        var dict = new PdfDictionary(_document);
                        ReadDictionary(dict, false);
                        items.Add(dict);
                        break;

                    case Symbol.BeginStream:
                        throw new NotImplementedException();

                    // Not expected here:
                    //case Symbol.None:
                    //case Symbol.Keyword:
                    //case Symbol.EndStream:
                    //case Symbol.EndArray:
                    //case Symbol.EndDictionary:
                    //case Symbol.Obj:
                    //case Symbol.EndObj:
                    //case Symbol.XRef:
                    //case Symbol.Trailer:
                    //case Symbol.StartXRef:
                    //case Symbol.Eof:
                    default:
                        ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "", _lexer.DumpNeighborhoodOfPosition());
                        SkipCharsUntil(stopSymbol);
                        return items;
                }
            }
            ParserDiagnostics.ThrowParserException("Unexpected end of file."); // TODO_OLD L10N using PsMsgs
            return items;  // Dummy code.
        }

        Symbol ScanNextToken(bool testForObjectReference = false)
            => _lexer.ScanNextToken(testForObjectReference);

        Symbol SkipCharsUntil(Symbol stop)
        {
            switch (stop)
            {
                case Symbol.EndDictionary:
                    return SkipCharsUntil(">>", stop);

                default:
                    Symbol symbol;
                    do
                    {
                        symbol = ScanNextToken();
                    } while (symbol != stop && symbol != Symbol.Eof);
                    return symbol;
            }
        }

        Symbol SkipCharsUntil(string text, Symbol stop)
        {
            int length = text.Length;
            int idx = 0;
            char ch;
            while ((ch = _lexer.ScanNextChar(true)) != Chars.EOF)
            {
                if (ch == text[idx])
                {
                    if (idx + 1 == length)
                    {
                        _lexer.ScanNextChar(true);
                        return stop;
                    }
                    idx++;
                }
                else
                    idx = 0;
            }
            return Symbol.Eof;
        }

        /// <summary>
        /// Reads the object ID and the generation and sets it into the specified object.
        /// </summary>
        void ReadObjectID(PdfObject? obj)
        {
            int objectNumber = ReadInteger();
            int generationNumber = ReadInteger();
            ReadSymbol(Symbol.Obj);
            obj?.SetObjectID(objectNumber, generationNumber);
        }

        PdfItem ReadReference(PdfReference iref, bool includeReferences)
        {
            // Should not come here anymore.
            throw new NotImplementedException("ReadReference");
        }

        /// <summary>
        /// Reads the next symbol that must be the specified one.
        /// </summary>
        Symbol ReadSymbol(Symbol symbol)
        {
            Symbol current = ScanNextToken(symbol == Symbol.ObjRef);
            if (symbol != current)
                ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "Expected a symbol.", _lexer.DumpNeighborhoodOfPosition());
            return current;
        }

        /// <summary>
        /// Reads a name from the PDF data stream. The preceding slash is part of the result string.
        /// </summary>
        string ReadName()
        {
            var symbol = ScanNextToken(false);
            if (symbol != Symbol.Name)
                ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "Expected a name.", _lexer.DumpNeighborhoodOfPosition());
            return _lexer.Token;
        }

        /// <summary>
        /// Reads an integer value directly from the PDF data stream.
        /// </summary>
        int ReadInteger()
        {
            Symbol symbol = _lexer.ScanNextToken(false);
            if (symbol == Symbol.Integer)
                return _lexer.TokenToInteger;

            if (symbol == Symbol.LongInteger)
            {
                // Should not happen or is a bug in the parser.
                Debug.Assert(false, "ReadInteger found a long integer.");
            }

            if (symbol == Symbol.R)
            {
                Debug.Assert(false, "Should not come here.");

                SizeType position = _lexer.Position;
                //        MoveToObject(lexer.Token);
                ReadObjectID(null);
                int n = ReadInteger();
                ReadSymbol(Symbol.EndObj);
                _lexer.Position = position;
                return n;
            }
            ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "Expected an integer.", _lexer.DumpNeighborhoodOfPosition());
            return 0;
        }

        /// <summary>
        /// Reads an offset value (int or long) directly from the PDF data stream.
        /// </summary>
        SizeType ReadSize()
        {
            Symbol symbol = _lexer.ScanNextToken(false);

#if USE_LONG_SIZE
            if (symbol is Symbol.Integer or Symbol.LongInteger)
                return _lexer.TokenToLongInteger;
#else
            if (symbol is Symbol.Integer)
                return _lexer.TokenToInteger;

            if (symbol is Symbol.LongInteger)
                throw new PdfReaderException("File too large"); // Should not come here.
#endif
            ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "Expected an integer (size).", _lexer.DumpNeighborhoodOfPosition());
            return 0;
        }

        /// <summary>
        /// Reads the PdfObject of the reference, no matter if it’s saved at document level or inside an ObjectStream.
        /// </summary>
        internal PdfObject ReadIndirectObject(PdfReference pdfReference, SuppressExceptions? suppressObjectOrderExceptions, bool withoutDecrypting = false)
        {
            try
            {
                var objectID = pdfReference.ObjectID;
                var pdfObject = pdfReference.Value;

                // Return already loaded PdfObject.
                if (pdfObject != null!)
                {
                    Debug.Assert(_document.IrefTable.Contains(objectID));
                    return pdfObject;
                }

                var isInObjectStream = pdfReference.Position == -1;

                // Option 1: Load object from ObjectStream.
                if (isInObjectStream)
                {
                    pdfObject = ReadIndirectObjectFromObjectStreamInternal(objectID, suppressObjectOrderExceptions);
                    if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                        return null!;
                }
                // Option 2: Load object on file level.
                else
                {
                    pdfObject = ReadObjectInternal(null, objectID, false, false, suppressObjectOrderExceptions);
                    if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                        return null!;

                    // Decrypt file level object.
                    if (!withoutDecrypting)
                        SecurityManager.GetEffectiveSecurityHandler(_document)?.DecryptObject(pdfObject);
                }

                // Set maximum object number.
                _document.IrefTable.MaxObjectNumber = Math.Max(_document.IrefTable.MaxObjectNumber, objectID.ObjectNumber);

                Debug.Assert(_document.IrefTable.Contains(pdfReference.ObjectID));

                return pdfObject;
            }
            catch (Exception ex)
            {
                //Debug.WriteLine(ex.Message);
                PdfSharpLogHost.PdfReadingLogger.LogError(ex.Message);
                // Rethrow exception to notify caller.
                throw;
            }
        }

        PdfObject ReadIndirectObjectFromObjectStreamInternal(PdfObjectID objectID, SuppressExceptions? suppressObjectOrderExceptions)
        {
#if true
            // New code: Get the ObjectStream’s parser and the offset for the ObjectID from _objectStreamObjectSources and load the object.

            // Try to get the entry with the parser and the offset for the ObjectID.
            if (!_objectStreamObjectSources.TryGetValue(objectID, out var objectStreamObjectSource))
            {
                SuppressExceptions.HandleError(suppressObjectOrderExceptions, () => throw TH.PdfReaderException_ObjectCouldNotBeFoundInObjectStreams());
                return null!;
            }

            var objectStreamParser = objectStreamObjectSource.Parser;
            var offset = objectStreamObjectSource.Offset;

            // Set position in parser for the object stream and read object.
            objectStreamParser._lexer.Position = offset;
            var pdfObject = objectStreamParser.ReadObjectInternal(null, objectID, false, true, suppressObjectOrderExceptions);
            if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                return null!;
            return pdfObject;
#else
            // Old code: Scan each ObjectStream for the offset of the ObjectID and load it, if found.
            // Get the ObjectStream and its Parser from _objectStreamsWithParsers.
            // Scanning each ObjectStream for each objectID lead to performance issues.
            // The retry code lead to huge performance problems because of extensive Contains() checks.
            // It could be omitted in the new code as the code after the foreach loop was not executed in any test.
            // It seems to be obsolete and written before PdfReader executed ReadAllObjectStreamsAndTheirReferences() before ReadAllIndirectObjects().

            var doNextRound = true;
            var checkedObjectStreams = new List<PdfObjectStream>();

            // If the object can’t be loaded immediately, retry loading after updating ObjectStreams.
            while (doNextRound)
            {
                foreach (var objectStreamWithParser in _objectStreamsWithParsers.Values)
                {
                    var objectStream = objectStreamWithParser.ObjectStream;

                    if (checkedObjectStreams.Contains(objectStream))
                        continue;

                    checkedObjectStreams.Add(objectStream);

                    if (objectStream.TryGetObjectOffset(objectID, out var offset, suppressObjectOrderExceptions))
                    {
                        if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                            return null!;

                        var objectStreamParser = objectStreamWithParser.Parser;
                        objectStreamParser._lexer.Position = offset;
                        var pdfObject = objectStreamParser.ReadObjectInternal(null, objectID, false, true, suppressObjectOrderExceptions);
                        if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                            return null!;
                        return pdfObject;
                    }
                }

                //Debug.WriteLine($"Reading indirect object with ID {objectID} from ObjectStream will be retried.");
                PdfSharpLogHost.PdfReadingLogger.LogWarning($"Reading indirect object with ID {objectID} from ObjectStream will be retried.");

                // Load skippedObjectStreamNumbers in the next round and reset skippedObjectStreamNumbers variable.
                var oldObjectStreamCount = _objectStreamsWithParsers.Count;
                // Maybe there are more references known now.
                ReadAllObjectStreamsAndTheirReferences();

                // Retry, if the number of ObjectStreams has changed.
                doNextRound = _objectStreamsWithParsers.Count > oldObjectStreamCount;
            }

            //Debug.WriteLine($"Reading indirect object with ID {objectID} from ObjectStream finally failed.");
            PdfSharpLogHost.PdfReadingLogger.LogError($"Reading indirect object with ID {objectID} from ObjectStream finally failed.");

            throw TH.PdfReaderException_ObjectCouldNotBeFoundInObjectStreams();
#endif
        }

        /// <summary>
        /// Reads the PdfObjects of all known references, no matter if they are saved at document level or inside an ObjectStream.
        /// </summary>
        internal void ReadAllIndirectObjects()
        {
            var pdfReferences = _document.IrefTable.AllReferences;
            foreach (var pdfReference in pdfReferences)
            {
                if (pdfReference.Value == null!)
                {
                    var pdfObject = ReadIndirectObject(pdfReference, null);

                    Debug.Assert(pdfObject.Reference == pdfReference);
                    pdfObject.Reference = pdfReference;
                    Debug.Assert(pdfObject.Reference.Value != null, "Something went wrong.");
                }
                else
                {
                    Debug.Assert(_document.IrefTable.Contains(pdfReference.ObjectID));
                }
            }
        }

        List<PdfObjectID> LoadObjectStreamIDs(PdfReference[] pdfReferences)
        {
            // The PDF Reference 1.7 states in chapter 7.5.6 (Incremental Updates):
            // "When a conforming reader reads the file,
            //  it shall build its cross-reference information in such a way that the
            //  most recent copy of each object shall be the one accessed from the file."

            // IrefTable.AllReferences is sorted by ObjectId which gives older objects preference
            // (as they typically have lower ObjectIds).
            // For xref-streams, we revert the order, so that the most current object is read first.
            // This is because Parser.ReadObject does not overwrite an object that was already collected.

            // Collect xref streams.
            var xrefStreams = pdfReferences.Select(x => x.Value).OfType<PdfCrossReferenceStream>().ToList();
            // Sort them so the last xref stream is read first.
            // TODO_OLD: Is this always sufficient? (haven’t found any issues so far testing with ~1300 PDFs...)
            xrefStreams.Sort((a, b) => (int)((b.Reference?.Position ?? 0) - (a.Reference?.Position ?? 0)));

            // By checking the CrossReferenceStream entries, we can get all ObjectStream IDs without loading all file level objects now.
            var objectStreamNumbers = new HashSet<int>();
            foreach (var xrefStream in xrefStreams)
            {
                Debug.Assert(_document.IrefTable.Contains(xrefStream.ObjectID));

                // Loop CrossReferenceStream entries to compressed objects.
                foreach (var item in xrefStream.Entries.Where(x => x.Type == 2))
                {
                    var objectStreamNumber = (int)item.Field2;
                    objectStreamNumbers.Add(objectStreamNumber);
                }
            }

            var objectStreamIDs = objectStreamNumbers.Select(x => new PdfObjectID(x)).ToList();
            return objectStreamIDs;
        }

        /// <summary>
        /// Reads all ObjectStreams and the references to the PdfObjects they hold.
        /// </summary>
        internal void ReadAllObjectStreamsAndTheirReferences()
        {
#if true
            // New code: Add an entry for each ObjectID saved in an ObjectStream to _objectStreamObjectSources.
            // Each entry holds the ObjectStream’s parser and the offset, to be able to directly load the object later.

            var pdfReferences = _document.IrefTable.AllReferences;

            var nextObjectStreamIDsToLoad = LoadObjectStreamIDs(pdfReferences);
            int nextObjectStreamIDsCount;

            int thisObjectStreamIDsCount;

            // If any ObjectStream can’t be loaded immediately because its stream length is saved in another ObjectStream, retry it in the next round.
            // Repeat while there are nextObjectStreamIDsToLoad and while their count has changed
            // (if it is unchanged, no more ObjectStream could be loaded, so we suppose cyclic references).
            do
            {
                // Get the next ObjectStreams to load.
                var thisObjectStreamIDsToLoad = nextObjectStreamIDsToLoad;
                thisObjectStreamIDsCount = thisObjectStreamIDsToLoad.Count;

                // Reset nextObjectStreamIDsToLoad to restart gathering.
                nextObjectStreamIDsToLoad = [];

                foreach (var objectStreamID in thisObjectStreamIDsToLoad)
                {
                    var objectStreamReference = _document.IrefTable[objectStreamID];

                    // Suppress exceptions that may be caused by not yet available objects.
                    var suppressObjectOrderExceptions = new SuppressExceptions();

                    // Read the PdfObjectStream object.
                    var objectStream = ReadObjectStream(objectStreamReference!, suppressObjectOrderExceptions);
                    if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                    {
                        // Exceptional case: Reset objectStreamReference. Value back to null, because it could not be read
                        // properly and that may cause further errors.
                        objectStreamReference?.ResetObject();

                        // ObjectStream could not be loaded. Maybe its stream length is saved in an ObjectStream not yet loaded. Try it again in the next round.
                        nextObjectStreamIDsToLoad.Add(objectStreamID);

                        PdfSharpLogHost.PdfReadingLogger.LogWarning("Loading ObjectStream with ID {objectStreamID} will be retried.", objectStreamID);

                        // Read next ObjectStream.
                        continue;
                    }

                    // Create the parser for the object stream.
                    var objectStreamParser = new Parser(_document, new MemoryStream(objectStream.Stream!.UnfilteredValue), _documentParser);

                    // Get all ObjectIDs and offsets of objects residing in the object stream.
                    var objectIDsWithOffset = objectStream.ReadObjectIDsWithOffsets();

                    // Save all ObjectIDs with the parser of its ObjectStream and its offset.
                    foreach (var objectIDWithOffset in objectIDsWithOffset)
                    {
                        var objectID = objectIDWithOffset.Key;
                        var offset = objectIDWithOffset.Value;

                        // PDFsharp reads objects from high addresses down to low addresses.
                        // Thus, the newest object should be read first.
                        // For duplicate IDs, we keep the first object and ignore objects read later.
                        if (!_objectStreamObjectSources.TryGetValue(objectID, out _))
                        {
                            // Add object with new objectID.
                            _objectStreamObjectSources.Add(objectID, (objectStreamParser, offset));

                            // Create and add reference to the object if not existing yet.
                            if (!_document.IrefTable.Contains(objectID))
                            {
                                // -1 indicates compressed object.
                                var iref = PdfReference.CreateForObjectID(objectID, -1);

                                _document.IrefTable.Add(iref);
                            }
                        }
                        else
                        {
                            // Ignore object with objectID already on the list.
                            PdfSharpLogHost.PdfReadingLogger.LogWarning("Ignoring object with ID {objectID} because an object with that ID was already read.", objectID);
                        }
                    }
                }

                nextObjectStreamIDsCount = nextObjectStreamIDsToLoad.Count;
            } while (nextObjectStreamIDsCount > 0 && nextObjectStreamIDsCount != thisObjectStreamIDsCount);

            // Handle ObjectStreams that could not be loaded.
            if (nextObjectStreamIDsCount > 0)
            {
                PdfSharpLogHost.PdfReadingLogger.LogError($"Loading ObjectStreams with IDs {String.Join(", ", nextObjectStreamIDsToLoad)} finally failed.");

                throw new ObjectNotAvailableException($"Could not load the ObjectStreams with the following ObjectNumbers: {String.Join(", ", nextObjectStreamIDsToLoad)}. " +
                                                      $"Perhaps there is a cyclic reference between ObjectStreams, whose stream lengths are saved in an object inside the other ObjectStream.");
            }
#else
            // Old code: Add an entry for each ObjectStreamID to _objectStreamsWithParsers.
            // Each entry holds the ObjectStream and its Parser, to be able to scan the ObjectStreams later.
            // _objectStreamsWithParsers.ContainsKey(objectStreamID) caused performance issues and could be omitted, as the loop does not save the parser for an ObjectStream a second time.
            
            var pdfReferences = _document.IrefTable.AllReferences;

            var objectStreamIDsToLoad = LoadObjectStreamIDs(pdfReferences);

            var skippedObjectStreamIDs = new List<PdfObjectID>();
            var doNextRound = true;

            // If any ObjectStream can’t be loaded immediately because its stream length is saved in an ObjectStream, retry it later.
            // Repeat while not all object streams are load and object streams were still added in the last round, to retry loading
            // for objects streams that could not be loaded by now.
            while (objectStreamIDsToLoad.Count > 0 && doNextRound)
            {
                doNextRound = false;
                foreach (var objectStreamID in objectStreamIDsToLoad)
                {
                    if (!_objectStreamsWithParsers.ContainsKey(objectStreamID))
                    {
                        PdfReference? objectStreamReference = null;
                        objectStreamReference = _document.IrefTable[objectStreamID];
                        
                        // Suppress exceptions that may be caused by not yet available objects.
                        var suppressObjectOrderExceptions = new SuppressExceptions();

                        var objectStream = ReadObjectStream(objectStreamReference!, suppressObjectOrderExceptions);
                        if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                        {
                            // Exceptional case: Reset objectStreamReference. Value back to null, because it could not be read
                            // properly and that may cause further errors.
                            objectStreamReference?.ResetObject();

                            // Try it again in the next round.
                            skippedObjectStreamIDs.Add(objectStreamID);

                            //Debug.WriteLine($"Loading ObjectStream with ID {objectStreamID} will be retried.");
                            PdfSharpLogHost.PdfReadingLogger.LogWarning($"Loading ObjectStream with ID {objectStreamID} will be retried.");

                            // Read next object.
                            continue;
                        }

                        var objectStreamParser = new Parser(_document, new MemoryStream(objectStream.Stream.UnfilteredValue), _documentParser);
                        _objectStreamsWithParsers.Add(objectStreamID, (objectStream, objectStreamParser));

                        // Read and add all References to objects residing in the object stream.
                        objectStream.ReadReferences(_document.IrefTable);

                        // Try a next round as long as at least one ObjectStream could be loaded.
                        doNextRound = true;
                    }
                }

                // Load skippedObjectStreamNumbers in the next round and reset skippedObjectStreamNumbers variable.
                objectStreamIDsToLoad = skippedObjectStreamIDs;
                skippedObjectStreamIDs = [];
            }

            if (objectStreamIDsToLoad.Any())
            {
                //Debug.WriteLine($"Loading ObjectStreams with IDs {String.Join(", ", objectStreamIDsToLoad)} finally failed.");
                PdfSharpLogHost.PdfReadingLogger.LogError($"Loading ObjectStreams with IDs {String.Join(", ", objectStreamIDsToLoad)} finally failed.");

                throw new ObjectNotAvailableException($"Could not load the ObjectStreams with the following ObjectNumbers: {String.Join(", ", objectStreamIDsToLoad)}. " +
                                                      $"Perhaps there is a cyclic reference between ObjectStreams, whose stream lengths are saved in an object inside the other ObjectStream.");
            }
#endif
        }

        PdfObjectStream ReadObjectStream(PdfReference reference, SuppressExceptions? suppressObjectOrderExceptions)
        {
            if (reference.Value == default!)
            {
                ReadIndirectObject(reference, suppressObjectOrderExceptions);
                if (SuppressExceptions.HasError(suppressObjectOrderExceptions))
                    return null!;
            }

            Debug.Assert(reference.Value != null, "The object shall be read in by PdfReader.ReadIndirectObjectsFromIrefTable() before accessing it.");

            if (reference.Value is not PdfObjectStream pdfObjectStream)
            {
                Debug.Assert(((PdfDictionary)reference.Value).Elements.GetName("/Type") == "/ObjStm");

                pdfObjectStream = new PdfObjectStream((PdfDictionary)reference.Value, _documentParser);
                Debug.Assert(pdfObjectStream.Reference == reference);
                // objectStream.Reference = iref; Superfluous, see Assert in line before.
                Debug.Assert(pdfObjectStream.Reference.Value != null, "Something went wrong.");
            }
            Debug.Assert(pdfObjectStream != null);

            if (pdfObjectStream == null)
                throw new Exception("Something went wrong here.");

            return pdfObjectStream;
        }

        /// <summary>
        /// Reads the object stream header as pairs of integers from the beginning of the 
        /// stream of an object stream. Parameter first is the value of the First entry of
        /// the object stream object.
        /// </summary>
        internal int[][] ReadObjectStreamHeader(int n, int first)
        {
            // TODO_OLD: Concept for general error  handling.
            // If the stream is corrupted a lot of things can go wrong here.
            // Does it make sense to do a more detailed error checking?

            // Create n pairs of integers with object number and offset.
            int[][] header = new int[n][];
            for (int idx = 0; idx < n; idx++)
            {
                int number = ReadInteger();
#if DEBUG_
                if (number == 1074)
                    _ = typeof(int);
#endif
                int offset = ReadInteger() + first;  // Calculate absolute offset.
                header[idx] = [number, offset];
            }
            return header;
        }

        /// <summary>
        /// Reads the cross-reference table(s) and their trailer dictionary or
        /// cross-reference streams.
        /// </summary>
        internal PdfTrailer ReadTrailer()
        {
            SizeType length = _lexer.PdfLength;

            // Implementation note 18 Appendix  H:
            // Acrobat viewers require only that the %%EOF marker appear somewhere within the last 1024 bytes of the file.
            SizeType idx;
            if (length <= 1030)
            {
                // Reading the final 30 bytes should work for all files. But often it does not.
                string trail = _lexer.ScanRawString(length - 31, 30); //lexer.Pdf.Substring(length - 30);
                idx = trail.LastIndexOf("startxref", StringComparison.Ordinal);
                _lexer.Position = length - 31 + idx;
            }
            else
            {
                // For larger files we read 1 kiB - in most cases we find 'startxref' in that range.
                string trail = _lexer.ScanRawString(length - 1031, 1030);
                idx = trail.LastIndexOf("startxref", StringComparison.Ordinal);
                _lexer.Position = length - 1031 + idx;
            }

            // SAP sometimes creates files with a size of several MByte and places 'startxref' somewhere in the middle...
            if (idx == -1)
            {
#if true
                idx = _lexer.FindLastMarker("startxref");
#else
// DELETE 2026-12-31
                PdfSharpLogHost.Logger.LogError("Cannot find 'startxref' within the last 1024 bytes of the PDF file.");
                // If 'startxref' was still not found yet, read the file completely.
                if (length > int.MaxValue)
                {
                    //TODO_OLD: Implement chunking to read long files.
                    throw new NotImplementedException(
                        "Reading >2GiB files with a 'startxref' in the middle not implemented.");
                }
                string trail = _lexer.ScanRawString(0, (int)length);

                idx = trail.LastIndexOf("startxref", StringComparison.Ordinal);
#endif

                if (idx == -1)
                    throw new Exception("The StartXRef table could not be found, the file cannot be opened.");

                _lexer.Position = idx;
            }

            ReadSymbol(Symbol.StartXRef);
            // Read position behind 'startxref'.
            var xrefPosition = ReadSize();

            try
            {
                ReadTrailerChain(xrefPosition);
            }
            catch (Exception ex) when (_options.RecoverBrokenCrossReferenceTable)
            {
                // The table does not describe the file. Locate the objects instead and build
                // a table from them. A well-formed file never reaches this path.
                PdfSharpLogHost.Logger.LogError(ex,
                    "Reading the cross-reference table failed. Trying to rebuild it from the objects in the file.");

                ResetCrossReferenceInformation();
                _document.Trailer = TryRecoverCrossReferenceTable(_document.IrefTable)!;

                // Report the original problem if the file cannot be rebuilt either.
                if (_document.Trailer == null!)
                    throw;
            }
            return _document.Trailer;
        }

        /// <summary>
        /// Reads the trailer at the specified position and all previous ones.
        /// </summary>
        void ReadTrailerChain(SizeType position)
        {
            _lexer.Position = position;

            // Read all trailers.
            PdfTrailer? newerTrailer = null;
            while (true)
            {
                var trailer = ReadXRefTableAndTrailer(_document.IrefTable);

                // Return the first found trailer, which is the one 'startxref' points to.
                // This is the current trailer, even for incrementally updated files.
                if (_document.Trailer == null!)
                    _document.Trailer = trailer ?? NRT.ThrowOnNull<PdfTrailer>();

                // Add previous trailer to the newerTrailer, if existing.
                if (newerTrailer != null)
                    newerTrailer.PreviousTrailer = trailer;

                // Break if there is no previous trailer.
                int prev = trailer != null ? trailer.Elements.GetInteger(PdfTrailer.Keys.Prev) : 0;
                if (prev == 0)
                    break;

                // Continue loading previous trailer and cache this one as the newerTrailer to add its previous trailer.
                _lexer.Position = prev;
                newerTrailer = trailer;
            }
        }

        /// <summary>
        /// Reads cross-reference table(s) and trailer(s).
        /// </summary>
        PdfTrailer? ReadXRefTableAndTrailer(PdfCrossReferenceTable xrefTable)
        {
            Debug.Assert(xrefTable != null);

            var symbol = ScanNextToken();

            if (symbol == Symbol.XRef)
            {
                // Case: Entry is it a cross-reference table.
                // Reference: 3.4.3  Cross-Reference Table / Page 93
                while (true)
                {
                    symbol = ScanNextToken();
                    if (symbol == Symbol.Integer)
                    {
                        int start = _lexer.TokenToInteger;
                        int length = ReadInteger();
                        for (int id = start; id < start + length; id++)
                        {
                            SizeType position = ReadSize();
                            int generation = ReadInteger();
                            ReadSymbol(Symbol.Keyword);
                            string token = _lexer.Token;
                            // Skip start entry.
                            if (id == 0)
                                continue;
                            // Skip unused entries.
                            if (token != "n")
                                continue;

                            int idToUse = id;
#if true
                            // The following issue in PDF files is rare, but must be fixed here to prevent PdfReference with wrong IDs.
                            // We found PDF files where the ID of the referenced object was misaligned by one relative to
                            // its number from the xref table. 
                            // Check if the object at the address has the correct ID and generation.
                            if (!CheckXRefTableEntry(position, id, generation, out var idChecked, out var generationChecked))
                            {
                                // Found the keyword "obj", but ID or generation did not match.
                                // There is a producer app where ID is off by one.
                                // In this case we use the ID from the object, not the ID from the XRef table.
                                if (generation == generationChecked && id == idChecked + 1)
                                {
                                    idToUse = idChecked;
                                }
                                else
                                {
                                    // File is corrupt, but try to recover it by using the ID we found at the location.
                                    idToUse = idChecked;
                                    //ParserDiagnostics.ThrowParserException("Invalid entry in XRef table, ID=" + id + ", Generation=" + generation + ", Position=" + position + ", ID of referenced object=" + idChecked + ", Generation of referenced object=" + generationChecked);  // TODO_OLD L10N using PsMsgs
                                }
                                var message = id == idChecked ?
                                    Invariant($"Object ID/generation mismatch: Object at position {position} has ID '{id} {generation}' according to xref table and ID '{idChecked} {generationChecked}' at its position of file.") :
                                    Invariant($"Object ID mismatch: Object at position {position} has ID '{id}' according to xref table and ID '{idChecked}' at its position of file.");
                                PdfSharpLogHost.Logger.LogError(message);
                            }
#endif
                            // Even if it is restricted, an object can exist in more than one subsection.
                            // (PDF Reference Implementation Notes 15).
                            var objectID = new PdfObjectID(idToUse, generation);
                            // Ignore the latter one.
                            if (xrefTable.Contains(objectID))
                                continue;

                            var iref = PdfReference.CreateForObjectID(objectID, position);
                            xrefTable.Add(iref);
                        }
                    }
                    else if (symbol == Symbol.Trailer)
                    {
                        ReadSymbol(Symbol.BeginDictionary);
                        var trailer = new PdfTrailer(_document);
                        ReadDictionary(trailer, false);
                        return trailer;
                    }
                    else
                        ParserDiagnostics.HandleUnexpectedToken(_lexer.Token, "Expected a PDF trailer.", _lexer.DumpNeighborhoodOfPosition());
                }
            }
            // ReSharper disable once RedundantIfElseBlock because of code readability.
            else if (symbol == Symbol.Integer)
            {
                // Case: Entry is a cross-reference stream.
                // Reference: 3.4.7  Cross-Reference Streams / Page 93
                // TODO_OLD: We have not yet tested PDF files larger than 2 GiB because we have none and cannot produce one.

                // The parsed integer is the object ID of the cross-reference stream object.
                return ReadXRefStream(xrefTable);
            }
            return null;
        }

        /// <summary>
        /// Checks the x reference table entry. Returns true if everything is correct.
        /// Returns false if the keyword "obj" was found, but ID or Generation are incorrect.
        /// Throws an exception otherwise.
        /// </summary>
        /// <param name="position">The position where the object is supposed to be.</param>
        /// <param name="id">The ID from the XRef table.</param>
        /// <param name="generation">The generation from the XRef table.</param>
        /// <param name="idChecked">The identifier found in the PDF file.</param>
        /// <param name="generationChecked">The generation found in the PDF file.</param>
        bool CheckXRefTableEntry(SizeType position, int id, int generation, out int idChecked, out int generationChecked)
        {
            // We found a lot of PDF files with wrong position in xref table:
            // …〈LF〉42 0 obj〈LF〉…
            //           ^
            // The offsets points behind the numbers.
            // Should we handle this wrong case?
            SizeType origin = _lexer.Position;
            idChecked = -1;
            generationChecked = -1;
            try
            {
                _lexer.Position = position;
                idChecked = ReadInteger();
                generationChecked = ReadInteger();
                //// TODO_OLD Should we use ScanKeyword here?
                //ReadKSymbol(Symbol.Keyword);
                //string token = _lexer.Token;
                Symbol symbol = _lexer.ScanNextToken(false);
                if (symbol != Symbol.Obj)
                    ParserDiagnostics.ThrowParserException(Invariant($"Invalid entry in XRef table, ID={id} {generation} at position={position}")); // TODO_OLD L10N using PsMsgs

                if (id != idChecked || generation != generationChecked)
                    return false;
            }
            catch (PdfReaderException)
            {
                throw;
            }
            catch (Exception ex)
            {
                ParserDiagnostics.ThrowParserException("Invalid entry in XRef table, ID=" + id + ", Generation=" + generation + ", Position=" + position, ex); // TODO_OLD L10N using PsMsgs
            }
            finally
            {
                _lexer.Position = origin;
            }
            return true;
        }

        /// <summary>
        /// Reads cross-reference stream(s).
        /// </summary>
        PdfTrailer ReadXRefStream(PdfCrossReferenceTable xrefTable)
        {
            // Read cross-reference stream.
            //Debug.Assert(_lexer.Symbol == Symbol.Integer);

            var xrefStart = _lexer.Position - _lexer.Token.Length;

            int number = _lexer.TokenToInteger;
            int generation = ReadInteger();
            // According to specs, generation number "shall not" be "other than zero".
            // Debug.Assert(generation == 0);
            if (generation != 0)
            {
                // Considered to be an error, but without consequences.
                PdfSharpLogHost.Logger.LogError(
                    $"Generation number of object '{number} {generation}' " +
                    "which is cross-reference stream shall not be other than zero.");
            }

            // Reference 2.0: 7.5.7  Object streams / Page 61
            // Quote
            // "The following objects shall not be stored in an object stream: [...]
            // Objects with a generation number other than zero"

            ReadSymbol(Symbol.Obj);
            ReadSymbol(Symbol.BeginDictionary);
            var objectID = new PdfObjectID(number, generation);

            var xrefStream = new PdfCrossReferenceStream(_document);

            ReadDictionary(xrefStream, false);
            ReadSymbol(Symbol.BeginStream);
#if true
            ReadDictionaryStream(xrefStream, null);
#else
            ReadStreamFromXRefTable(xrefStream);
#endif

            // Usually, the cross-reference stream and its reference have not been read yet.
            if (!xrefTable.Contains(objectID))
            {
                var iref = PdfReference.CreateFromObject(xrefStream, objectID, xrefStart);
                xrefTable.Add(iref);
            }
            // If a cross-reference stream B is referenced in the /Prev key of another cross-reference stream A dictionary,
            // it doesn’t have to be referenced in the cross-reference stream A itself.
            // But if it is, its reference has been already created, when reading all the cross-reference stream A
            // references. So we reuse this reference here, but set the value,
            // as the object itself has not been read, when reading the references.
            else
            {
                var oldIref = xrefTable.AllReferences.First(x => x.ObjectID == objectID);
                oldIref.Value = xrefStream;

                if (oldIref.Position != xrefStart)
                {
                    PdfSharpLogHost.PdfReadingLogger.LogError("Object '{ObjectID}' already exists in xref table’s references, referring to position {Position}. The latter one referring to position {Position} is used. " +
                                                              $"This should not occur. If you think this is a bug in PDFsharp, please visit {UrlLiterals.LinkToCannotOpenPdfFile} for further information.", oldIref.ObjectID, oldIref.Position, xrefStart);

                    oldIref.Position = xrefStart;
                }
            }

            Debug.Assert(xrefStream.Stream != null);
            //string sValue = new RawEncoding().GetString(xrefStream.Stream.UnfilteredValue,);
            //_ = typeof(int);
            byte[] bytes = xrefStream.Stream.UnfilteredValue;

            // We found PDF files with invalid size entry.
            int size = xrefStream.Elements.GetInteger(PdfCrossReferenceStream.Keys.Size, false, Int32.MaxValue);
            if (size == Int32.MaxValue)
            {
                var value = xrefStream.Elements.GetValue(PdfCrossReferenceStream.Keys.Size, VCF.NoTransform)?.ToString() ?? "(no value)";
                throw new InvalidOperationException(
                    $"The /Size entry in a cross-reference stream has the invalid value '{value}'.");
            }
            var index = xrefStream.Elements.GetValue(PdfCrossReferenceStream.Keys.Index) as PdfArray;
            int prev = xrefStream.Elements.GetInteger(PdfCrossReferenceStream.Keys.Prev);
            var w = (PdfArray?)xrefStream.Elements.GetValue(PdfCrossReferenceStream.Keys.W);
            // May look like this:
            // W[1 2 1] ¤ Index[7 12] ¤ Size 19

            // Setup subsections.
            int subsectionCount;
            int[][] subsections = null!;
            int subsectionEntryCount = 0;
            if (index == null)
            {
                // Setup with default values.
                subsectionCount = 1;
                subsections = new int[subsectionCount][];
                subsections[0] = [0, size]; // HACK_OLD: What is size? Contradiction in PDF reference.
                subsectionEntryCount = size;
            }
            else
            {
                // Read subsections from array.
                Debug.Assert(index.Elements.Count % 2 == 0);
                subsectionCount = index.Elements.Count / 2;
                subsections = new int[subsectionCount][];
                for (int idx = 0; idx < subsectionCount; idx++)
                {
                    subsections[idx] = [index.Elements.GetInteger(2 * idx), index.Elements.GetInteger(2 * idx + 1)];
                    subsectionEntryCount += subsections[idx][1];
                }
            }

            // W key.
            Debug.Assert(w?.Elements.Count == 3);
            int[] wsize = [w.Elements.GetInteger(0), w.Elements.GetInteger(1), w.Elements.GetInteger(2)];
            int wsum = StreamHelper.WSize(wsize);
#if DEBUG_
            if (wsum * subsectionEntryCount != bytes.Length)
                _ = typeof(int);
#endif
            // BUG_OLD: This assertion fails with original PDF 2.0 documentation (ISO_32000-2_2020(en).pdf)
            //Debug.Assert(wsum * subsectionEntryCount == bytes.Length, "Check implementation here.");
#if DEBUG_ && CORE
            if (PdfDiagnostics.TraceXrefStreams)
            {
                int testcount = subsections[0][1];
                int[] currentSubsection = subsections[0];
                for (int idx = 0; idx < testcount; idx++)
                {
                    uint field1 = StreamHelper.ReadBytes(bytes, idx * wsum, wsize[0]);
                    uint field2 = StreamHelper.ReadBytes(bytes, idx * wsum + wsize[0], wsize[1]);
                    uint field3 = StreamHelper.ReadBytes(bytes, idx * wsum + wsize[0] + wsize[1], wsize[2]);
                    string res = String.Format("{0,2:00}: {1} {2,5} {3}  // ", idx, field1, field2, field3);
                    switch (field1)
                    {
                        case 0:
                            res += "Free list entry: object number, generation number";
                            break;

                        case 1:
                            res += "Not compressed: offset, generation number";
                            break;

                        case 2:
                            res += "Compressed: object stream object number, index in stream";
                            break;

                        default:
                            res += "??? Type undefined";
                            break;
                    }
                    Debug.WriteLine(res);
                }
            }
#endif
            int index2 = -1;
            for (int ssc = 0; ssc < subsectionCount; ssc++)
            {
                int abc = subsections[ssc][1];
                for (int idx = 0; idx < abc; idx++)
                {
                    index2++;

                    PdfCrossReferenceStream.CrossReferenceStreamEntry item = new()
                    {
                        Type = StreamHelper.ReadBytes(bytes, index2 * wsum, wsize[0]),
                        Field2 = StreamHelper.ReadBytes(bytes, index2 * wsum + wsize[0], wsize[1]),
                        Field3 = StreamHelper.ReadBytes(bytes, index2 * wsum + wsize[0] + wsize[1], wsize[2])
                    };

                    xrefStream.Entries.Add(item);

                    switch (item.Type)
                    {
                        case 0:
                            // Nothing to do, not needed.
                            break;

                        case 1: // offset / generation number
                            //// Even if it is restricted, an object can exist in more than one subsection.
                            //// (PDF Reference Implementation Notes 15).

                            SizeType position = (SizeType)item.Field2;
                            objectID = ReadObjectNumber(position);
#if DEBUG_
                            if (objectID.ObjectNumber == 1074)
                                _ = typeof(int);
#endif
                            // TODO Sometimes fails.
                            //Debug.Assert(objectID.GenerationNumber == item.Field3);

#if DEBUG
                            if (objectID.ObjectNumber == 96049)
                                _ = typeof(int);
#endif

                            // Ignore the latter one.
                            if (!xrefTable.Contains(objectID))
                            {
                                // Add iref for all uncompressed objects.
                                var iref = PdfReference.CreateForObjectID(objectID, position);
                                xrefTable.Add(iref);
                            }
#if DEBUG_
                            else
                            {
                                _ = typeof(int);
                            }
#endif
                            break;

                        case 2:
                            // Nothing to do yet.
                            break;
                    }
                }
            }

            // If set, replace the temporary PdfReferences in xrefStream.Elements, which were set when reading the XrefStream’s dictionary.
            // They have no position set, so reading them would assign the wrong objects to their PdfReference duplicates.
            // The actual references with the correct positions were read later to the xrefTable when reading the XrefStream’s stream.
            // These are the ones to replace the temporary ones.
            ReplaceTemporaryReferences(xrefStream, xrefTable);

            return xrefStream;
        }

        void ReplaceTemporaryReferences(PdfArray array, PdfCrossReferenceTable xrefTable)
        {
            for (var i = 0; i < array.Elements.Count; i++)
            {
                switch (array.Elements[i])
                {
                    case PdfReference reference:
                        {
                            var refID = reference.ObjectID;
                            var actualReference = xrefTable[refID];

                            if (reference != actualReference && actualReference != null)
                                array.Elements[i] = actualReference;
                            break;
                        }

                    case PdfDictionary dic:
                        ReplaceTemporaryReferences(dic, xrefTable);
                        break;

                    case PdfArray arr:
                        ReplaceTemporaryReferences(arr, xrefTable);
                        break;
                }
            }
        }

        void ReplaceTemporaryReferences(PdfDictionary dictionary, PdfCrossReferenceTable xrefTable)
        {
            // Dictionary elements are modified inside the loop. Avoid "Collection was modified; enumeration operation may not execute" error occuring in net 4.6.2.
            // There is no way to access KeyValuePairs via index natively to use a for loop with.
            // Instead, enumerate Keys and get value via Elements[key], which should be O(1).
            foreach (var key in dictionary.Elements.Keys)
            {
                var value = dictionary.Elements[key];

                switch (value)
                {
                    case PdfReference reference:
                        {
                            var refID = reference.ObjectID;
                            var actualReference = xrefTable[refID];

                            if (reference != actualReference && actualReference != null)
                                dictionary.Elements[key] = actualReference;
                            break;
                        }

                    case PdfDictionary dict:
                        ReplaceTemporaryReferences(dict, xrefTable);
                        break;

                    case PdfArray arr:
                        ReplaceTemporaryReferences(arr, xrefTable);
                        break;
                }
            }
        }

        /// <summary>
        /// Parses a PDF date string.
        /// </summary>
        internal static bool TryParseDate(string pdfDate, out DateTimeOffset? dateTime)
        {
            dateTime = null;
            bool success = false;
            try
            {
            TryAgain:
                if (pdfDate.StartsWith("D:", StringComparison.Ordinal))
                {
                    // Format is
                    // D:YYYYMMDDHHmmSSOHH'mm'
                    //   ^2      ^10   ^16 ^20
                    // with O is '+', '-', or 'Z'.
                    int length = pdfDate.Length;
                    int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0, hh = 0, mm = 0;
                    char o = 'Z';
                    if (length >= 10)  // Can read date?
                    {
                        year = Int32.Parse(pdfDate.Substring(2, 4));
                        month = Int32.Parse(pdfDate.Substring(6, 2));
                        day = Int32.Parse(pdfDate.Substring(8, 2));
                        if (length >= 16)  // Can read time?
                        {
                            hour = Int32.Parse(pdfDate.Substring(10, 2));
                            minute = Int32.Parse(pdfDate.Substring(12, 2));
                            second = Int32.Parse(pdfDate.Substring(14, 2));
                            if (length >= 22)  // Can read offset? Do not care about trailing ‘'’.
                            {
                                if ((o = pdfDate[16]) != 'Z')
                                {
                                    hh = Int32.Parse(pdfDate.Substring(17, 2));
                                    mm = Int32.Parse(pdfDate.Substring(20, 2));
                                }
                            }
                        }
                    }

                    var offset = TimeSpan.Zero;
                    if (o != 'Z')
                    {
                        offset = new TimeSpan(hh, mm, 0);
                        if (o == '-')
                            offset = offset.Negate();
                    }

                    // There are miserable PDF tools around the world.
                    month = Math.Min(Math.Max(month, 1), 12);

                    dateTime = new(year, month, day, hour, minute, second, offset);
                    success = true;
                }
                else
                {
                    // Some dumb PDF creator tools use plain English date format.
                    if (DateTimeOffset.TryParse(pdfDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
                    {
                        dateTime = result;
                        success = true;
                    }
                    else
                    {
                        // Try again with starting “D:”. The specs say it is optional.
                        pdfDate = "D:" + pdfDate;
                        goto TryAgain;
                    }
                }
            }
            catch (Exception)
            {
                // If we cannot parse datetime, just eat it, but give a hint in DEBUG build.
                //Debug.Assert(false, ex.Message);
                PdfSharpLogHost.PdfReadingLogger.LogError("Date string '{Date}' could not be parsed.", pdfDate);
                success = false;
            }
            return success;
        }

        /// <summary>
        /// Saves the current parser state, which is the lexer Position and the Symbol,
        /// in a ParserState struct.
        /// </summary>
        ParserState SaveState()
        {
            return new ParserState
            {
                Position = _lexer.Position,
                Symbol = _lexer.Symbol
            };
        }

        /// <summary>
        /// Restores the current parser state from a ParserState struct.
        /// </summary>
        void RestoreState(ParserState state)
        {
            _lexer.Position = state.Position;
            _lexer.Symbol = state.Symbol;
        }

        struct ParserState
        {
            public SizeType Position;
            public Symbol Symbol;
        }

        readonly PdfDocument _document;
        readonly PdfReaderOptions _options;
        readonly Lexer _lexer;
#if true
        // Holds the parser and the offset for each ObjectID residing in an ObjectStream.
        readonly Dictionary<PdfObjectID, (Parser Parser, SizeType Offset)> _objectStreamObjectSources = new();
#else
        // Holds the ObjectStream and the parser for each ObjectStream’s ObjectID.
        readonly Dictionary<PdfObjectID, (PdfObjectStream ObjectStream, Parser Parser)> _objectStreamsWithParsers = new();
#endif
        readonly Parser _documentParser;
        int _endStreamNotFoundCounter = 0;
        readonly ILogger _logger;
    }

    static class StreamHelper
    {
        public static int WSize(int[] w)
        {
            Debug.Assert(w.Length == 3);
            return w[0] + w[1] + w[2];
        }

        public static uint ReadBytes(byte[] bytes, int index, int byteCount)
        {
            uint value = 0;
            for (int idx = 0; idx < byteCount; idx++)
            {
                value *= 256;
                value += bytes[index + idx];
            }
            return value;
        }
    }
}
