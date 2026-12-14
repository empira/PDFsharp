// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Drawing.Internal;
using PdfSharp.Fonts;
using PdfSharp.Fonts.Internal;
using PdfSharp.Internal.OpenType;
using System.ComponentModel;
using PdfSharp.Internal.Threading;
#if GDI
using GdiFont = System.Drawing.Font;
using GdiFontFamily = System.Drawing.FontFamily;
using GdiFontStyle = System.Drawing.FontStyle;
#endif
#if WPF
using System.Windows.Markup;
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfTypeface = System.Windows.Media.Typeface;
using WpfGlyphTypeface = System.Windows.Media.GlyphTypeface;
#endif

// v7.0 Ready

#pragma warning disable CS1591 // TODO_DOC: Missing XML comment for publicly visible type or member

namespace PdfSharp.Drawing
{
    /// <summary>
    /// Defines a particular format for text, including font face, size, and style attributes.
    /// </summary>
    /// <remarks>
    /// The API of this class is similar to System.Drawing.Font class.
    /// </remarks>
    [DebuggerDisplay("{" + nameof(DebuggerDisplay) + "}")]
    public sealed class XFont : IXFontInternals
    {
        // XFont objects are not cached. They are a simple a thin wrapper around XGlyphTypeface.

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class.
        /// </summary>
        /// <param name="familyName">Name of the font family.</param>
        /// <param name="emSize">The em size.</param>
        public XFont(string familyName, double emSize)
            : this(familyName, emSize, XFontStyleEx.Regular, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class.
        /// </summary>
        /// <param name="familyName">Name of the font family.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        public XFont(string familyName, double emSize, XFontStyleEx style)
            : this(familyName, emSize, style, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class.
        /// </summary>
        /// <param name="familyName">Name of the font family.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        /// <param name="pdfOptions">Additional PDF options.</param>
        public XFont(string familyName, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions)
        {
            _originalFamilyName = familyName;
            _emSize = emSize;
            _style = style;
            _pdfOptions = pdfOptions;
            Initialize();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class with enforced style simulation.
        /// Only for testing PDFsharp.
        /// </summary>
        internal XFont(string familyName, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions, XStyleSimulations styleSimulations)
        {
            _originalFamilyName = familyName;
            _emSize = emSize;
            _style = style;
            _pdfOptions = pdfOptions;
            OverrideStyleSimulations = true;
            StyleSimulations = styleSimulations;
            Initialize();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class.
        /// Not yet implemented.
        /// </summary>
        /// <param name="familyName">Name of the family.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The style.</param>
        /// <param name="weight">The weight.</param>
        /// <param name="fontStretch">The font stretch.</param>
        /// <param name="pdfOptions">The PDF options.</param>
        /// <param name="styleSimulations">The style simulations.</param>
        /// <exception cref="System.NotImplementedException">XFont</exception>
        //[Obsolete("Not yet implemented.")]
        internal XFont(string familyName, double emSize, XFontStyle style, XFontWeight weight, XFontStretch fontStretch,
            XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
        {
            GlyphTypeface = XGlyphTypeface.GetOrCreateFrom(familyName, style, weight, fontStretch, pdfOptions, styleSimulations);
            _originalFamilyName = GlyphTypeface.FamilyName;
            _emSize = emSize;
            _style = (GlyphTypeface.IsBold ? XFontStyleEx.Bold : XFontStyleEx.Regular) |
                     (GlyphTypeface.IsItalic ? XFontStyleEx.Italic : XFontStyleEx.Regular);
            _pdfOptions = pdfOptions ?? new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding);
            OverrideStyleSimulations = styleSimulations != null && styleSimulations != XStyleSimulations.None;
            StyleSimulations = styleSimulations ?? XStyleSimulations.None;
            Initialize();
        }

        ///// <summary>
        ///// Initializes a new instance of the <see cref="XFont"/> class.
        ///// Not yet implemented.
        ///// </summary>
        ///// <param name="typeface">The typeface.</param>
        ///// <param name="emSize">The em size.</param>
        ///// <param name="pdfOptions">The PDF options.</param>
        ///// <param name="styleSimulations">The style simulations.</param>
        ///// <exception cref="System.NotImplementedException">XFont</exception>
        //[Obsolete("Not yet implemented.")]
        //public XFont(XTypeface typeface, double emSize, XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
        //{
        //    throw new NotImplementedException(nameof(XFont));
        //}

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class.
        /// Not yet implemented.
        /// </summary>
        /// <param name="xGlyphTypeface">The typeface.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="pdfOptions">The PDF options.</param>
        /// <param name="styleSimulations">The style simulations.</param>
        public XFont(XGlyphTypeface xGlyphTypeface, double emSize, XPdfFontOptions? pdfOptions = null, XStyleSimulations? styleSimulations = null)
        {
            GlyphTypeface = xGlyphTypeface;
            _originalFamilyName = xGlyphTypeface.FamilyName;
            _emSize = emSize;
            _style = (xGlyphTypeface.IsBold ? XFontStyleEx.Bold : XFontStyleEx.Regular) |
                     (xGlyphTypeface.IsItalic ? XFontStyleEx.Italic : XFontStyleEx.Regular);
            _pdfOptions = pdfOptions ?? new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding);
            OverrideStyleSimulations = styleSimulations != null && styleSimulations != XStyleSimulations.None;
            StyleSimulations = styleSimulations ?? XStyleSimulations.None;
            Initialize();
        }
#if GDI
        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Drawing.FontFamily.
        /// </summary>
        /// <param name="fontFamily">The System.Drawing.FontFamily.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        public XFont(GdiFontFamily fontFamily, double emSize, XFontStyleEx style)
            : this(fontFamily, emSize, style, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Drawing.FontFamily.
        /// </summary>
        /// <param name="fontFamily">The System.Drawing.FontFamily.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        /// <param name="pdfOptions">Additional PDF options.</param>
        public XFont(GdiFontFamily fontFamily, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions)
        {
            _originalFamilyName = fontFamily.Name;
            GdiFontFamily = fontFamily;
            _emSize = emSize;
            _style = style;
            _pdfOptions = pdfOptions;
            var gdiFont = new GdiFont(fontFamily, (float)emSize, (GdiFontStyle)style);
            InitializeFromGdi(gdiFont);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Drawing.Font.
        /// </summary>
        /// <param name="font">The System.Drawing.Font.</param>
        public XFont(GdiFont font)
            : this(font, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Drawing.Font.
        /// </summary>
        /// <param name="font">The System.Drawing.Font.</param>
        /// <param name="pdfOptions">Additional PDF options.</param>
        public XFont(GdiFont font, XPdfFontOptions pdfOptions)
        {
            if (font.Unit != GraphicsUnit.World)
                throw new ArgumentException("Font must use GraphicsUnit.World.");

            Debug.Assert(font.Name == font.FontFamily.Name);
            _originalFamilyName = font.Name;
            _emSize = font.Size;
            _style = FontStyleFrom(font);
            _pdfOptions = pdfOptions;
            InitializeFromGdi(font);
        }
#endif

#if WPF
        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Windows.Media.FontFamily.
        /// </summary>
        /// <param name="fontFamily">The System.Windows.Media.FontFamily.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        public XFont(WpfFontFamily fontFamily, double emSize, XFontStyleEx style)
            : this(fontFamily, emSize, style, new(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Drawing.FontFamily.
        /// </summary>
        /// <param name="fontFamily">The System.Windows.Media.FontFamily.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="style">The font style.</param>
        /// <param name="pdfOptions">Additional PDF options.</param>
        public XFont(WpfFontFamily fontFamily, double emSize, XFontStyleEx style, XPdfFontOptions pdfOptions)
        {
            _originalFamilyName = fontFamily.FamilyNames[XmlLanguage.GetLanguage("en-US")];
            WpfFontFamily = fontFamily;
            _emSize = emSize;
            _style = style;
            _pdfOptions = pdfOptions;
            InitializeFromWpf();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont" /> class from a System.Windows.Media.Typeface.
        /// </summary>
        /// <param name="typeface">The System.Windows.Media.Typeface.</param>
        /// <param name="emSize">The em size.</param>
        public XFont(WpfTypeface typeface, double emSize)
            : this(typeface, emSize, new XPdfFontOptions(GlobalFontSettings.DefaultFontEncoding))
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="XFont"/> class from a System.Windows.Media.Typeface.
        /// </summary>
        /// <param name="typeface">The System.Windows.Media.Typeface.</param>
        /// <param name="emSize">The em size.</param>
        /// <param name="pdfOptions">Additional PDF options.</param>
        public XFont(WpfTypeface typeface, double emSize, XPdfFontOptions pdfOptions)
        {
            WpfTypeface = typeface;
            //Debug.Assert(font.Name == font.FontFamily.Name);
            _originalFamilyName = typeface.FontFamily.FamilyNames[XmlLanguage.GetLanguage("en-US")];
            _emSize = emSize;
            _pdfOptions = pdfOptions;
            InitializeFromWpf();
        }
#endif

//// Methods
//public Font(Font prototype, FontStyle newStyle);
//public Font(FontFamily family, float emSize);
//public Font(string familyName, float emSize);
//public Font(FontFamily family, float emSize, FontStyle style);
//public Font(FontFamily family, float emSize, GraphicsUnit unit);
//public Font(string familyName, float emSize, FontStyle style);
//public Font(string familyName, float emSize, GraphicsUnit unit);
//public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit);
//public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit);
////public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet);
////public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet);
////public Font(FontFamily family, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont);
////public Font(string familyName, float emSize, FontStyle style, GraphicsUnit unit, byte gdiCharSet, bool gdiVerticalFont);
//public object Clone();
//static FontFamily CreateFontFamilyWithFallback(string familyName);
//private void Dispose(bool disposing);
//public override bool Equals(object? obj);
//protected override void Finalize();
//public static Font FromHdc(IntPtr hdc);
//public static Font FromHfont(IntPtr hfont);
//public static Font FromLogFont(object lf);
//public static Font FromLogFont(object lf, IntPtr hdc);
//public override int GetHashCode();

        /// <summary>
        /// Initializes this instance by computing the glyph typeface, font family, font source and TrueType font face.
        /// (PDFsharp currently only deals with TrueType fonts.)
        /// </summary>
        void Initialize()
        {
#if DEBUG_
            if (_familyName == "Segoe UI Semilight" && (_style & XFontStyleEx.BoldItalic) == XFontStyleEx.Italic)
                _ = typeof(int);
#endif
            FontResolvingOptions fontResolvingOptions = OverrideStyleSimulations
                ? new FontResolvingOptions(_style, StyleSimulations)
                : new FontResolvingOptions(_style);

            if (GlyphTypeface == null!)
            {
                // In principle an XFont is an XGlyphTypeface plus an em-size.
                GlyphTypeface = XGlyphTypeface.GetOrCreateFrom(_originalFamilyName, fontResolvingOptions);

                // TODO HACK move to XGlyphTypeface
                GlyphTypeface.OtFont.SetFontEmbedding((OpenTypeFontEmbedding)_pdfOptions.FontEmbedding);
            }
            CreateDescriptorAndInitializeFontMetrics();
        }

#if GDI
        /// <summary>
        /// A GDI+ font object is used to set up the internal font objects.
        /// </summary>
        void InitializeFromGdi(GdiFont gdiFont)
        {
            // Debug.Assert(false);  // TODO
            try
            {
                Locks.EnterFontManagement();
                if (GdiFontFamily != null!)
                {
                    // Create font based on its family.
                    //GdiFont = 
                    //new GdiFont(GdiFontFamily, (float)_emSize, (GdiFontStyle)_style, GraphicsUnit.World);
                }

                if (GdiFont != null!)
                {
                    //_familyName = GdiFont.FontFamily.Name;
                    Debug.Assert(_originalFamilyName == GdiFont.FontFamily.Name);
                }
                else
                {
                    Debug.Assert(false);
                }

                if (GlyphTypeface == null!)
                    GlyphTypeface = XGlyphTypeface.GetOrCreateFromGdi(GdiFont);

                CreateDescriptorAndInitializeFontMetrics();
            }
            finally { Locks.ExitFontManagement(); }
        }
#endif

#if WPF
        void InitializeFromWpf()
        {
            // Debug.Assert(false);  // TODO
            if (WpfFontFamily != null)
            {
                WpfTypeface = FontHelper.CreateTypeface(WpfFontFamily, _style);
            }

            if (WpfTypeface != null)
            {
                //_originalFamilyName = WpfTypeface.FontFamily.FamilyNames[XmlLanguage.GetLanguage("en-US")];
                GlyphTypeface = XGlyphTypeface.GetOrCreateFromWpf(WpfTypeface) ?? NRT.ThrowOnNull<XGlyphTypeface>();
            }
            else
            {
                Debug.Assert(false);
            }

            if (GlyphTypeface == null!)
                GlyphTypeface = XGlyphTypeface.GetOrCreateFrom(_originalFamilyName, new FontResolvingOptions(_style));

            CreateDescriptorAndInitializeFontMetrics();
        }
#endif

        /// <summary>
        /// Code separated from Metric getter to make code easier to debug.
        /// (Setup properties in their getters caused side effects during debugging because Visual Studio calls a getter
        /// too early to show its value in a debugger window.)
        /// </summary>
        void CreateDescriptorAndInitializeFontMetrics()
        {
            Debug.Assert(_fontMetrics == null, "InitializeFontMetrics must only called once.");

            OtFontDescriptor = GlyphTypeface.OtFont.FontDescriptor;

            _fontMetrics = new XFontMetrics(OtFontDescriptor.Key, OtFontDescriptor.UnitsPerEm,
                OtFontDescriptor.Ascender, OtFontDescriptor.Descender, OtFontDescriptor.Leading,
                OtFontDescriptor.LineSpacing, OtFontDescriptor.CapHeight, OtFontDescriptor.XHeight,
                OtFontDescriptor.StemV, 0, 0, 0,
                OtFontDescriptor.UnderlinePosition, OtFontDescriptor.UnderlineThickness,
                OtFontDescriptor.StrikeoutPosition, OtFontDescriptor.StrikeoutSize);

            XFontMetrics fm = Metrics;

#if DEBUG_ && GDI
            int gdiValueUnitsPerEm = Font.FontFamily.GetEmHeight(Font.Style);
            Debug.Assert(gdiValueUnitsPerEm == UnitsPerEm);
            int gdiValueAscent = Font.FontFamily.GetCellAscent(Font.Style);
            Debug.Assert(gdiValueAscent == CellAscent);
            int gdiValueDescent = Font.FontFamily.GetCellDescent(Font.Style);
            Debug.Assert(gdiValueDescent == CellDescent);
            int gdiValueLineSpacing = Font.FontFamily.GetLineSpacing(Font.Style);
            Debug.Assert(gdiValueLineSpacing == CellSpace);
#endif
#if DEBUG_ && WPF
            int wpfValueLineSpacing = (int)Math.Round(Family.LineSpacing * _descriptor.UnitsPerEm);
            Debug.Assert(wpfValueLineSpacing == CellSpace);
#endif
            Debug.Assert(fm.UnitsPerEm == OtFontDescriptor.UnitsPerEm);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Gets the XFontFamily object associated with this font object.
        /// </summary>
        [Browsable(false)]
        public XFontFamily FontFamily => GlyphTypeface.FontFamily;

        /// <summary>
        /// Gets the font family name.
        /// </summary>
        // It is Name (and not FamilyName) because of the API in GDI Font class.
        public string Name => GlyphTypeface.FamilyName;

        /// <summary>
        /// The original family name as spelled by the user.
        /// It may differ in case from the family name of the font file.
        /// </summary>
        readonly string _originalFamilyName;

        /// <summary>
        /// Gets the em-size of this font measured in the unit of this font object.
        /// </summary>
        public double Size => _emSize;

        readonly double _emSize;

        /// <summary>
        /// Gets style information for this font object.
        /// </summary>
        [Browsable(false)]
        public XFontStyleEx Style => _style;

        readonly XFontStyleEx _style;

        /// <summary>
        /// Indicates whether this XFont object is bold.
        /// </summary>
        public bool Bold => (_style & XFontStyleEx.Bold) == XFontStyleEx.Bold;

        /// <summary>
        /// Indicates whether this XFont object is italic.
        /// </summary>
        public bool Italic => (_style & XFontStyleEx.Italic) == XFontStyleEx.Italic;

        /// <summary>
        /// Indicates whether this XFont object is stroke out.
        /// </summary>
        public bool Strikeout => (_style & XFontStyleEx.Strikeout) == XFontStyleEx.Strikeout;

        /// <summary>
        /// Indicates whether this XFont object is underlined.
        /// </summary>
        public bool Underline => (_style & XFontStyleEx.Underline) == XFontStyleEx.Underline;

        /// <summary>
        /// Indicates whether this XFont object is a symbol font.
        /// </summary>
        public bool IsSymbolFont => OtFontDescriptor.IsSymbolFont;

        /// <summary>
        /// Gets the PDF options of the font.
        /// </summary>
        public XPdfFontOptions PdfOptions => _pdfOptions ??= new();

        XPdfFontOptions _pdfOptions;

        /// <summary>
        /// Indicates whether this XFont is encoded as Unicode.
        /// Gets a value indicating whether text drawn with this font uses Unicode / CID encoding in the PDF document.
        /// </summary>
        //internal bool Unicode => _pdfOptions != null && _pdfOptions.FontEncoding == PdfFontEncoding.Unicode;
        internal bool UnicodeEncoding => _pdfOptions is { FontEncoding: PdfFontEncoding.Unicode };

        /// <summary>
        /// Gets a value indicating whether text drawn with this font uses ANSI encoding in the PDF document.
        /// </summary>
        internal bool AnsiEncoding => _pdfOptions is { FontEncoding: PdfFontEncoding.WinAnsi };

        /// <summary>
        /// Gets a value indicating whether the font encoding is determined from the characters used in the text.
        /// </summary>
        internal bool AutoEncoding => _pdfOptions is { FontEncoding: PdfFontEncoding.Automatic };

        internal FontType FontTypeFromUnicodeFlag =>
            UnicodeEncoding ? FontType.Type0Unicode
            : AnsiEncoding ? FontType.TrueTypeWinAnsi
            : throw new InvalidOperationException("Font type must be Unicode or WinAnsi encoding.");

        /// <summary>
        /// Gets the cell space for the font. The CellSpace is the line spacing, the sum of CellAscent and CellDescent and optionally some extra space.
        /// </summary>
        //public int CellSpace { get; private set; }
        public int CellSpace => OtFontDescriptor.LineSpacing;

        /// <summary>
        /// Gets the cell ascent, the area above the baseline that is used by the font.
        /// </summary>
        public int CellAscent => OtFontDescriptor.Ascender;

        /// <summary>
        /// Gets the cell descent, the area below the baseline that is used by the font.
        /// </summary>
        public int CellDescent => OtFontDescriptor.Descender;

        /// <summary>
        /// Gets the font metrics.
        /// </summary>
        public XFontMetrics Metrics => _fontMetrics;

        XFontMetrics _fontMetrics = null!;

        /// <summary>
        /// Returns the line spacing, in pixels, of this font. The line spacing is the vertical distance
        /// between the baselines of two consecutive lines of text. Thus, the line spacing includes the
        /// blank space between lines along with the height of the character itself.
        /// </summary>
        public double GetHeight()
        {
            double value = CellSpace * _emSize / UnitsPerEm;
            return value;
        }

        /// <summary>
        /// Returns the line spacing, in the current unit of a specified Graphics object, of this font.
        /// The line spacing is the vertical distance between the baselines of two consecutive lines of
        /// text. Thus, the line spacing includes the blank space between lines along with the height of
        /// </summary>
        [Obsolete("Use GetHeight() without parameter.")]
        public double GetHeight(XGraphics _)
            => throw new InvalidOperationException("Honestly: Use GetHeight() without parameter!");

        /// <summary>
        /// Gets the line spacing of this font as integer.
        /// Nowadays using GetHeight is mostly the better choice.
        /// </summary>
        [Browsable(false)]
        public int Height => (int)Math.Ceiling(GetHeight());

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        internal XGlyphTypeface GlyphTypeface { get; private set; } = null!;

        [Obsolete("Inconsistent naming, use GlyphTypeface.")]
        internal XGlyphTypeface XGlyphTypeface => GlyphTypeface;

        internal OpenTypeFontDescriptor OtFontDescriptor { get; private set; } = null!;

        OpenTypeFontDescriptor IXFontInternals.OtFontDescriptor => OtFontDescriptor;

        internal int UnitsPerEm => OtFontDescriptor.UnitsPerEm;

        int IXFontInternals.UnitsPerEm => UnitsPerEm;

        /// <summary>
        /// Override style simulations by using the value of StyleSimulations.
        /// </summary>
        internal bool OverrideStyleSimulations { get; set; }

        /// <summary>
        /// Used to enforce style simulations by renderer. For development purposes only.
        /// </summary>
        internal XStyleSimulations StyleSimulations { get; set; }

        public IXFontInternals Internals => this;

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

#if GDI
        /// <summary>
        /// Gets the GDI family.
        /// Can be null if font was created by a CFR.
        /// </summary>
        public GdiFontFamily? GdiFontFamily => field ?? GdiFont?.FontFamily ?? null;

        /// <summary>
        /// Gets the GDI font.
        /// Can be null if font was created by a CFR.
        /// </summary>
        internal GdiFont? GdiFont => GlyphTypeface.GdiFont;

        internal static XFontStyleEx FontStyleFrom(GdiFont font)
        {
            return
              (font.Bold ? XFontStyleEx.Bold : 0) |
              (font.Italic ? XFontStyleEx.Italic : 0) |
              (font.Strikeout ? XFontStyleEx.Strikeout : 0) |
              (font.Underline ? XFontStyleEx.Underline : 0);
        }

        /// <summary>
        /// Implicit conversion form GDI Font to XFont
        /// </summary>
        public static implicit operator XFont(GdiFont font) => new(font);
#endif

#if WPF
        /// <summary>
        /// Gets the WPF font family.
        /// Can be null if font was created by a CFR.
        /// </summary>
        internal WpfFontFamily? WpfFontFamily => field ?? GlyphTypeface.WpfFontFamily;

        /// <summary>
        /// Gets the WPF typeface.
        /// Can be null if font was created by a CFR.
        /// </summary>
        internal WpfTypeface? WpfTypeface
        {
            get => field ?? GlyphTypeface.WpfTypeface;
            private set;
        }
#endif

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        internal void CheckVersion() => GlyphTypeface.CheckVersion();

        /// <summary>
        /// Gets the DebuggerDisplayAttribute text.
        /// </summary>
        string DebuggerDisplay 
            => Invariant($"font=('{Name}' {Size:0.##}{(Bold ? " bold" : "")}{(Italic ? " italic" : "")} {GlyphTypeface.StyleSimulations})");
    }
}

namespace PdfSharp.Drawing.Internal
{
    /// <summary>
    /// Allows access to internal stuff of XFont without the need to pollute the public interface
    /// with internal technical stuff.
    /// </summary>
    public interface IXFontInternals
    {
        OpenTypeFontDescriptor OtFontDescriptor { get; }

        int UnitsPerEm { get; }
    }
}
