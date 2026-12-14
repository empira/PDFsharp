// MigraDoc - Creating Documents on the Fly
// See the LICENSE file in the solution root for more information.

using PdfSharp.Drawing;
using MigraDoc.DocumentObjectModel;

// v7.0.0 Ready

namespace MigraDoc.Rendering
{
    /// <summary>
    /// Helps to measure and handle fonts.
    /// </summary>
    static class FontHandler
    {
#if DEBUG_
        internal static int CreateFontCounter;
#endif
        /// <summary>
        /// Converts a DOM Font to an XFont.
        /// </summary>
        internal static XFont FontToXFont(Font font)
        {
            // Check if WeakReference is still valid and points to the font we need.
            if (_lastEntry != null &&
                _lastEntry.TryGetTarget(out var lastEntry))
            {
                if (lastEntry.Font == font)
                    return lastEntry.XFont;
            }

            XFontStyleEx style = GetXStyle(font);
#if DEBUG_
            if (StringComparer.OrdinalIgnoreCase.Compare(font.Name, "Segoe UI Semilight") == 0
                && (style & XFontStyleEx.BoldItalic) == XFontStyleEx.Italic)
                _ = typeof(int);
#endif
            var xFont = new XFont(font.Name, font.Size.Point, style);
#if DEBUG_
            CreateFontCounter++;
#endif
            _lastEntry =new(new(font, xFont));
            return xFont;
        }

        /// <summary>
        /// The single-entry font cache.
        /// </summary>
        internal sealed class FontCacheEntry
        {
            internal FontCacheEntry(Font font, XFont xFont)
            {
                Font = font;
                XFont = xFont;
            }

            internal readonly Font Font;
            internal readonly XFont XFont;
        }

        static volatile WeakReference<FontCacheEntry>? _lastEntry;

        internal static XFontStyleEx GetXStyle(Font font)
        {
            XFontStyleEx style = XFontStyleEx.Regular;
            if (font.Bold)
                style = font.Italic ? XFontStyleEx.BoldItalic : XFontStyleEx.Bold;
            else if (font.Italic)
                style = XFontStyleEx.Italic;
            return style;
        }

        internal static XUnitPt GetDescent(XFont font)
        {
#if PSG  // TODO  XG should work
            var descent = (font.FontFace.Height - font.FontFace.Baseline) * font.Size;
#if DEBUG
            XUnitPt descent2 = font.Metrics.Descent;
            var xxx = font.FontFamily.GetEmHeight(font.Style);
            descent2 *= font.Size;
            descent2 /= font.FontFamily.GetEmHeight(font.Style);
            //Debug.Assert(descent == descent2);
#endif
            return new(descent);
#else
            XUnitPt descent = font.Metrics.Descent;
            descent *= font.Size;
            descent /= font.FontFamily.GetEmHeight(font.Style);
            return descent;
#endif
        }

        internal static XUnitPt GetAscent(XFont font)
        {
#if PSG
            var ascent = font.FontFace.Baseline * font.Size;
#if DEBUG
            XUnitPt ascent2 = font.Metrics.Ascent;
            ascent2 *= font.Size;
            ascent2 /= font.FontFamily.GetEmHeight(font.Style);
            Debug.Assert(ascent == ascent2);
#endif
            return new(ascent);
#else
            XUnitPt ascent = font.Metrics.Ascent;
            ascent *= font.Size;
            ascent /= font.FontFamily.GetEmHeight(font.Style);
            return ascent;
#endif
        }

        internal static double GetSubSuperScaling(XFont font)
        {
#if PSG_
            return 0.8 * font.Size;  // TODO #PSG
#else
            return 0.8 * GetAscent(font) / font.GetHeight();
#endif
        }

        internal static XFont ToSubSuperFont(XFont font)
        {
            double size = font.Size * GetSubSuperScaling(font);
            return new XFont(font.Name, size, font.Style, font.PdfOptions);
        }

        internal static XBrush FontColorToXBrush(Font font)
        {
#if PSG_
            Debug.Assert(font.Document != null, "font.Document != null");
            return new XSolidBrush(ColorHelper.ToXColor(font.Color, font.Document.UseCmykColor));
#else
#if noCMYK
            return new XSolidBrush(XColor.FromArgb((int)font.Color.A, (int)font.Color.R, (int)font.Color.G, (int)font.Color.B));
#else
            Debug.Assert(font.Document != null, "font.Document != null");
            return new XSolidBrush(ColorHelper.ToXColor(font.Color, font.Document.UseCmykColor));
#endif
#endif
        }
    }
}
