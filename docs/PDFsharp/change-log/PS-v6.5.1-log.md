# PDFsharp 6.5.1 change log

A copy of the text below this line is added to `docs.pdfsharp.net` **PDFsharp** `History.md`.

## What’s new in version 6.5.1

### Breaking changes

*(none)*

### Features

**Default size for pages without MediaBox**  
If a page has no MediaBox, PDFsharp now assumes a page size of Letter format like Adobe Reader does.

**Support for RunLengthDecode**  
PDFsharp can now decode streams with filter RunLengthDecode.

**Optimized image mask creation for smaller PDF files**  
New switch `CreateImageMaskFromAlphaMask` in `PdfDocumentOptions` controls mask creation.  
False is the default, resulting in smaller files. Set it to true if you need the old behavior.  
Note: The old behavior is only relevant for Adobe Reader 4.0.

### Issues

**Added Adler32 checksum for FlateDecode streams**  
Streams with FlateDecode filter now have the Adler32 checksum in accordance with the relevant RFSs.

**Improved search for startxref**  
Search for startxref now also works for files much larger than 1 GiB.
