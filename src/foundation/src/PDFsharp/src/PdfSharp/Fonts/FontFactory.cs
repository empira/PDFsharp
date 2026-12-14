// PDFsharp - A .NET library for processing PDF
// See the LICENSE file in the solution root for more information.

using System.Text;
using PdfSharp.Internal;
using PdfSharp.Internal.Threading;
using PdfSharp.Internal.OpenType;
using Microsoft.Extensions.Logging;
using PdfSharp.Logging;
using PdfSharp.Drawing;
using PdfSharp.Fonts.Internal;
#if GDI
using System.Drawing;
using GdiFontFamily = System.Drawing.FontFamily;
using GdiFont = System.Drawing.Font;
#endif
#if WPF
using System.Windows;
using System.Windows.Media;
using System.Windows.Resources;
using WpfFontFamily = System.Windows.Media.FontFamily;
using WpfGlyphTypeface = System.Windows.Media.GlyphTypeface;
using WpfTypeface = System.Windows.Media.Typeface;
#endif

namespace PdfSharp.Fonts
{
     /// <summary>
     /// Provides functionality to map XGraphics typeface request to a physical font face.
     /// It implements the XGraphics font resolving.
     /// Starting with PDFsharp 7 font resolving based on PdfSharp.OpenType.
     /// PDFsharp Graphics does not use font resolvers but works together with XGraphics
     /// in the same process.
     /// </summary>
    static class FontFactory
    {
        /// <summary>
        /// Converts specified information about a required typeface into a specific font face.
        /// </summary>
        /// <param name="familyName">Name of the font family.</param>
        /// <param name="fontResolvingOptions">The font resolving options.</param>
        /// <param name="gTfKey">Typeface key if already known by caller, null otherwise.</param>
        /// <param name="useFallbackFontResolver">Use the fallback font resolver instead of regular one.</param>
        /// <returns>
        /// Information about the typeface, or null if no typeface can be found.
        /// </returns>
        public static FontResolverInfo? ResolveTypeface(string familyName, FontResolvingOptions fontResolvingOptions, string? gTfKey, bool useFallbackFontResolver)
        {
#if DEBUG
            if (GlobalFontSettings.NoFontResolvers)
                throw new NotSupportedException("Must not come here.");

            if (familyName.StartsWith("Lucida"))
                _ = typeof(int);
#endif
            if (String.IsNullOrEmpty(gTfKey))
                gTfKey = XGlyphTypeface.ComputeGlyphTypefaceKey(familyName, fontResolvingOptions);

            try
            {
                var fontResolverInfosCache = PsGlobals.Global.Fonts.PsFontResolverInfoCache;

                Locks.EnterFontManagement();

                // Was this typeface key requested before?
                if (fontResolverInfosCache.TryGetFontResolverInfo(gTfKey, out var fontResolverInfo))
                    return fontResolverInfo;

                // Case: This typeface was not yet resolved before.

                // Choose the font resolver to invoke.
                IFontResolverMarker? fontResolver;
                if (!useFallbackFontResolver)
                {
                    // Use regular font resolver if one is set.
                    fontResolver = GlobalFontSettings.FontResolver;
                }
                else
                {
                    // Use fallback font resolver if one is set.
                    fontResolver = GlobalFontSettings.FallbackFontResolver;
                    if (fontResolver != null)
                    {
                        // Set a flag to prevent the case that a font resolver used as fall back font resolver
                        // illegally tries to invoke PlatformFontResolver.ResolveTypeface.
                        _fallbackFontResolverInvoked = true;
                    }
                }

                // Is there a custom font resolver?
                if (fontResolver != null)
                {
                    // Case: Use custom font resolver.
                    //fontResolverInfo = fontResolver.ResolveTypeface(familyName, fontResolvingOptions.IsBold, fontResolvingOptions.IsItalic);
                    fontResolverInfo = fontResolver switch
                    {
                        IFontResolver fontResolver1 => fontResolver1.ResolveTypeface(familyName, fontResolvingOptions.IsBold, fontResolvingOptions.IsItalic),
                        IFontResolver2 fontResolver2 => fontResolver2.ResolveTypeface(familyName, XFontStyles.Normal, XFontWeights.Normal, XFontStretches.Normal), // TODO
                        _ => throw new ArgumentOutOfRangeException(nameof(fontResolver))
                    };


                    // If resolved by custom font resolver register info and font source.
                    // If the custom font resolver implementations calls the platform font resolver the registration is already done.
                    if (fontResolverInfo != null && fontResolverInfo is not PlatformFontResolverInfo)
                    {
                        RegisterResolverResult(fontResolver, familyName, fontResolvingOptions, fontResolverInfo, gTfKey);
                    }
                }
                else
                {
                    // Case: There was no custom font resolver set.
                    // Use platform font resolver except we are already in the case a fallback font resolver is used.
                    if (!useFallbackFontResolver)
                    {
                        // If it was successful resolver info and font source are cached
                        // automatically by PlatformFontResolver.ResolveTypeface.
                        fontResolverInfo = PlatformFontResolver.ResolveTypeface(familyName, fontResolvingOptions, gTfKey);
                    }
                }

                // Return value is null if the typeface could not be resolved.
                // In this case PDFsharp throws an exception.
                return fontResolverInfo;
            }
            finally
            {
                _fallbackFontResolverInvoked = false;
                Locks.ExitFontManagement();
            }
        }

        /// <summary>
        /// A flag that indicated that the fallback font resolver is invoked during a font resolution.
        /// The flag can safely be a static because it is only temporarily used during font resolving
        /// and that is always running protected by a lock.
        /// </summary>
        static bool _fallbackFontResolverInvoked; // Save to be static declaration.

        /// <summary>
        /// Register resolver info and font source for a custom font resolver.
        /// </summary>
        /// <param name="fontResolver"></param>
        /// <param name="familyName"></param>
        /// <param name="fontResolvingOptions"></param>
        /// <param name="fontResolverInfo"></param>
        /// <param name="xGlyphTypefaceKey"></param>
        /// <exception cref="InvalidOperationException"></exception>
        internal static void RegisterResolverResult(IFontResolverMarker fontResolver, string familyName, FontResolvingOptions fontResolvingOptions,
            FontResolverInfo fontResolverInfo, string xGlyphTypefaceKey)
        {
#if DEBUG
            if (GlobalFontSettings.NoFontResolvers)
                throw new NotSupportedException("Must not come here.");
#endif
#if CORE && DEBUG
            // Should be true in one of the following cases.
            // a) Core build and no custom font resolver is set.
            // b) Core build and custom font resolver is set and CFR calls PFR as fallback.
            bool platformInfo = fontResolverInfo is PlatformFontResolverInfo;
            if (platformInfo)
                Debug.Assert(fontResolver is WindowsPlatformFontResolver);
#endif
            try
            {
                var fontResolverInfoCache = PsGlobals.Global.Fonts.PsFontResolverInfoCache;
                var fontSourceCache = PsGlobals.Global.Fonts.PSFontSourceCache;

                Locks.EnterFontManagement();

                // OverrideStyleSimulations is true only for internal quality tests.
                // With this code we can force to simulate bold and/or italic for a font even if
                // a native font face with this style exists. This is useful only vor unit testing.
                if (fontResolvingOptions.OverrideStyleSimulations)
                {
                    // Override style simulation returned by CFR or PFR.
                    // We do not create a new object here to preserve the fact that the font resolver info
                    // comes from a platform font resolver.
                    fontResolverInfo.MustSimulateBold = fontResolvingOptions.MustSimulateBold;
                    fontResolverInfo.MustSimulateItalic = fontResolvingOptions.MustSimulateItalic;
                    // TODO What about the Key? Recalculate?
                }
                else
                {
                    // Update style simulations.
                    fontResolvingOptions.SetStyleSimulations(fontResolverInfo.MustSimulateBold, fontResolverInfo.MustSimulateItalic);
                }

                // TODO review this 
                // The resolver face name was never resolved before, because otherwise we would not come here.
                // But it is possible that it was mapped to the same face name for as another typeface earlier.
                if (fontResolverInfoCache.TryGetFontResolverInfo(fontResolverInfo.Key, out var existingFontResolverInfo))
                {
                    // Case: A new typeface was resolved to the same info as a previous one.
                    // Discard new object and reuse previous one.
                    fontResolverInfo = existingFontResolverInfo;
                    // Associate existing resolver info with the new typeface key.
                    fontResolverInfoCache.TryAddFontResolverInfo(xGlyphTypefaceKey, fontResolverInfo);
#if DEBUG_
                    // The font source should exist.
                    Debug.Assert(fontResolverInfosByName.ContainsKey(fontResolverInfo.FaceName));
#endif
                }
                else
                {
                    // Case: No such font resolver info exists.
                    // Add typeface key to fontResolverInfosByName.
                    // Thereby resolving a typeface with the same key is not needed anymore.
                    fontResolverInfoCache.TryAddFontResolverInfo(xGlyphTypefaceKey, fontResolverInfo); // Map TFK immediately to FRI.

                    // Add resolver info key to fontResolverInfosByName.
                    // Thereby a typeface with the same resolver info as a previous one is not cached twice.
                    fontResolverInfoCache.TryAddFontResolverInfo(fontResolverInfo.Key, fontResolverInfo);

                    // Create font source if it does not yet exist.
                    // The face name is considered to be unique. So check if it already exists.
                    // Note that different resolver infos may map to the same font face because
                    // of style simulation.
                    //if (fontSourcesByName.TryGetValue(fontResolverInfo.FaceName, out _))
                    if (fontSourceCache.TryGetFontSource(fontResolverInfo.FaceName, out var fontSource))
                    {
                        // Case: The font source exists, because a previous font resolver info comes
                        // with the same face name, but was different in style simulation flags.
                        // Nothing to do.
                    }
                    else
                    {
                        // Case: Get font bytes from custom font resolver and create font source.
                        byte[]? bytes = fontResolver switch
                        {
                            IFontResolver fontResolver1 => fontResolver1.GetFont(fontResolverInfo.FaceName),
                            IFontResolver2 fontResolver2 => fontResolver2.GetFont(fontResolverInfo.FaceName).ToArray(),
                            _ => throw new ArgumentOutOfRangeException(nameof(fontResolver))
                        };

                        if (bytes == null || bytes.Length == 0)
                        {
                            // Throw exception if font resolver provides no bytes for it own face name.
                            var message =
                                $"The custom font resolver '{fontResolver.GetType().FullName}' resolved for typeface '{familyName}" +
                                $"{(fontResolvingOptions.IsItalic ? " italic" : "")}{(fontResolvingOptions.IsBold ? " bold" : "")}' " +
                                $"the face name '{fontResolverInfo.FaceName}', but returned no bytes for this name. " +
                                "This is most likely a bug in your custom font resolver.";
                            PdfSharpLogHost.Logger.LogCritical(message);
                            throw new InvalidOperationException(message);
                        }

                        // Create a new font source if no such one exists. It can already exist if a
                        // custom font resolver returns the same bytes for more than one face name.
                        fontSource = XFontSource.GetOrCreateFrom(bytes);

                        // Add font source’s font resolver name if it is different to the face key.
                        if (String.Compare(fontResolverInfo.FaceName, fontSource.Key,
                                StringComparison.OrdinalIgnoreCase) != 0)
                        {
                            string xgtKey = XGlyphTypeface.ComputeGlyphTypefaceKey(fontResolverInfo.FaceName, fontResolvingOptions);
                            fontSourceCache.TryAddFontSource(fontResolverInfo.FaceName, fontSource);
                        }
                    }

                    var fam = familyName;
                    var key = xGlyphTypefaceKey;
                    Debug.Assert(key.StartsWith(fam));
                    //if (fam != fontSource.OTFont.FontDescriptor.SubfamilyName)
                    //{
                    //    // var xxx = new OpenTypeFontDescriptor(fontFace, )
                    //}
                }
            }
            finally { Locks.ExitFontManagement(); }
        }

        // ========== FontResolverInfo ==========

        internal static void CacheFontResolverInfo(string typefaceKey, FontResolverInfo fontResolverInfo/*, FontResolvingOptions fontResolvingOptions*/)
        {
#if DEBUG
            if (GlobalFontSettings.NoFontResolvers)
                throw new NotSupportedException("Must not come here.");
#endif
            var fontResolverInfosBCache = PsGlobals.Global.Fonts.PsFontResolverInfoCache;
            // Check whether identical font is already registered.
            if (fontResolverInfosBCache.TryGetFontResolverInfo(typefaceKey, out _))
            {
                // Should never come here.
                throw new InvalidOperationException($"A font file with different content already exists with the specified face name '{typefaceKey}'.");
            }

            if (fontResolverInfosBCache.TryGetFontResolverInfo(fontResolverInfo.Key, out _))
            {
                // Should never come here.
                throw new InvalidOperationException($"A font resolver already exists with the specified key '{fontResolverInfo.Key}'.");
            }
            // Add to both dictionaries.
            fontResolverInfosBCache.TryAddFontResolverInfo(typefaceKey, fontResolverInfo);
            fontResolverInfosBCache.TryAddFontResolverInfo(fontResolverInfo.Key, fontResolverInfo);
        }

        public static void CheckInvocationOfPlatformFontResolver()
        {
#if DEBUG
            if (GlobalFontSettings.NoFontResolvers)
                throw new NotSupportedException("Must not come here.");
#endif
            if (!Locks.IsFontManagementLookTaken())
                throw new InvalidOperationException("You must not call PlatformFontResolver.ResolveTypeface if you are not calling from within a font resolver.");

            if (_fallbackFontResolverInvoked)
                throw new InvalidOperationException("You must not call PlatformFontResolver.ResolveTypeface from within a fallback font resolver");
        }

        internal static void Reset()
        {
            try
            {
                Locks.EnterFontManagement();
                PsGlobals.Global.Fonts.FontResolverInfosByKey.Clear();
                PsGlobals.Global.Fonts.PSFontSourcesByFaceName.Clear();
                PsGlobals.Global.Fonts.PSFontSourcesByChecksum.Clear();
                PsGlobals.Global.Fonts.PSGlyphTypefacesByKey.Clear();
                PsGlobals.Global.Fonts.PSFontFamiliesByName.Clear();
#if CORE
                // Also requires a reset.
                PlatformFontResolver.Reset();
#endif
            }
            finally { Locks.ExitFontManagement(); }
        }

        internal static string GetFontCachesState()
        {
            var state = new StringBuilder();
            //int count;

            var now = DateTimeOffset.Now;
            state.Append(Invariant($"{now:s}\n"));

            // Font resolver infos.
            state.Append(PsGlobals.Global.Fonts.PsFontResolverInfoCache.GetFontResolverInfoCacheState());

            // Font sources.
            state.Append(PsGlobals.Global.Fonts.PSFontSourceCache.GetFontSourceCacheState());

            // XGlyphTypeface by name.
            state.Append(PsGlobals.Global.Fonts.PSGlyphTypefaceCache.GetGlyphTypefaceCacheState());

            // Font families (FontFamilyInternal) by name.
            state.Append(PsGlobals.Global.Fonts.PSFontFamilyCache.GetFontFamilyCacheState());

            // Append OpenType states.
            state.Append(OtGlobals.Global.GetCacheState());
            return state.ToString();
        }
    }
}

namespace PdfSharp.Internal
{
    using Fonts;

    partial class PsGlobals
    {
        //partial class PsFontStorage
        //{
        //    /// <summary>
        //    /// Maps font resolver key to font resolver info.
        //    /// Key is GTfK.
        //    /// </summary>
        //    public readonly ConcurrentDictionary<string, FontResolverInfo> FontResolverInfosByName =
        //        new(StringComparer.Ordinal);  // Not OrdinalIgnoreCase because of B/b and I/i.
        //}
    }
}
