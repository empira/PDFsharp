# 7.0.0 change log

This text is copied to `docs.pdfsharp.net`.

## What’s new in version 7.0.0 Preview 3

Font handling was refactored to allow future extensions of PDFsharp.  
You shouldn't notice any differences, but if you do, please let us know.

### Breaking changes

*(none)*

### General features

Support for **.NET 11** and **.NET SDK 11.0**  
We added .NET 11 to our platform list.  
We made changes to make our PDFsharp solution work with the .NET 11 SDK that comes with Visual Studio 18.12.  
We still have .NET 8 and .NET 9 on the list even though support ended in November 2026. Use at your own risk.

### General issues

**Updated package references**  
Package System.Security.Cryptography.Pkcs was marked as vulnerable hours after we published 7.0.0 Preview 2.  
Package references were updated for Preview 3.
