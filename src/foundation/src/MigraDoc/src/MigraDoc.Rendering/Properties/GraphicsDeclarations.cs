// MigraDoc - Creating Documents on the Fly
// See the LICENSE file in the solution root for more information.

#pragma warning disable CS1591

#if PSG
global using PdfSharp.Graphics.XGfx;
global using XPoint = PdfSharp.Graphics.Point;
global using XRect = PdfSharp.Graphics.Rect;
global using XSize = PdfSharp.Graphics.Size;
global using XMatrix = PdfSharp.Graphics.Media.Matrix;
global using XColor = PdfSharp.Graphics.Color;
global using XColors = PdfSharp.Graphics.Colors;
//global using XPen = PdfSharp.Graphics.Media.Pen;
//global using XPens = PdfSharp.Graphics.Media.Pens;
//global using XLineJoin = PdfSharp.Graphics.Media.PenLineJoin;
global using XDashStyle = PdfSharp.Graphics.Media.DashStyle;
global using XDashStyles = PdfSharp.Graphics.Media.DashStyles;
//global using XBrush = PdfSharp.Graphics.Media.Brush;
//global using XBrushes = PdfSharp.Graphics.Media.Brushes;
//global using XSolidBrush = PdfSharp.Graphics.Media.SolidColorBrush;
global using XLinearGradientBrush = PdfSharp.Graphics.Media.SolidColorBrush;
global using XUnit = PdfSharp.Graphics.Unit;
global using XUnitPt = PdfSharp.Graphics.UnitPt;

global using PdfSharp.Graphics.Media.MatrixExtensions;

#if PSGX
global using XGraphics = PdfSharp.Graphics.XGfx.PsgXGraphics;
global using XGraphicsState = PdfSharp.Graphics.XGfx.PsgXGraphicsState;
global using XPen = PdfSharp.Graphics.XGfx.PsgXPen;
global using XPens = PdfSharp.Graphics.XGfx.PsgXPens;
global using XLineJoin = PdfSharp.Graphics.XGfx.PsgXLineJoin;
global using XLineCap = PdfSharp.Graphics.XGfx.PsgXLineCap;
global using XBrush = PdfSharp.Graphics.XGfx.PsgXBrush;
global using XSolidBrush = PdfSharp.Graphics.XGfx.PsgXSolidBrush;
global using XBrushes = PdfSharp.Graphics.XGfx.PsgXBrushes;
#else
global using XGraphics = PdfSharp.Graphics.Media.DrawingContext;
global using XGraphicsState = int;
#endif
//global using XFont = PdfSharp.Graphics.Text.FontFace;
global using XFont = PdfSharp.Graphics.XGfx.PsgXFont;
//global using XFontStyleEx = PdfSharp.Graphics.XGfx.XFontStyleEx;
#else
using System.Runtime.CompilerServices;
#endif

using System.Runtime.InteropServices;
using PdfSharp.Drawing;

#if PSG_
using PdfSharp.Graphics;
using PdfSharp.Pdf;
using PdfSharp.Fonts;
#endif
