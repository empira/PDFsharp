# PDFsharp 7.0.0 change log

A copy of the text below this line is added to `docs.pdfsharp.net` **PDFsharp** `History.md`.

## What’s new in version 7.0.0 Preview 3

### Breaking changes

**Consolidated Security Settings**  
The older classes still exist, but are now marked as obsolete.  
`PdfSecurityManager` is obsolete -> use `SecurityManager` instead.  
`PdfDocument.SecurityHandler` is obsolete -> use `SecurityManager.GetSecurityHandler(pdfDocument)` instead.

Also see breaking changes in general history.

### Features

**Improved support for malformed PDF files**  
PDFsharp is now more resilient when opening non-conforming PDF files.

**Default size for pages without MediaBox**  
If a page has no MediaBox, PDFsharp now assumes a page size of Letter format like Adobe Reader does.

**Support for RunLengthDecode**  
PDFsharp can now decode streams with filter RunLengthDecode.

**Optimized image mask creation for smaller PDF files**  
New switch `CreateImageMaskFromAlphaMask` in `PdfDocumentOptions` controls mask creation.  
False is the default, resulting in smaller files. Set it to true if you need the old behavior.  
Note: The old behavior is only relevant for Adobe Reader 4.0.

**Font handling improvements**  
Font handling was reworked internally to support forthcoming enhancements.

### Issues

**Added Adler32 checksum for FlateDecode streams**  
Streams with FlateDecode filter now have the Adler32 checksum in accordance with the relevant RFSs.

**Improved search for startxref**  
Search for startxref now also works for files much larger than 1 GiB.
