using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Fonts;

namespace FontStretchDemo
{
    // 1️⃣ Custom matcher – only overrides the fallback method.
    public class LoggingFontMatcher : FontMatcher
    {
        // Called when the engine cannot find a suitable font in the lookup folders.
        public override byte[] MatchFontFallback(FontMatchingProperties props, int charCode)
        {
            // 2️⃣ Read the stretch value (float) from the matching properties.
            float stretch = props.FontStretch;

            // 3️⃣ Log it – you could also use the value to pick a different font.
            Console.WriteLine($"Requested char code: {charCode} – Font stretch: {stretch}");

            // Return null to let the engine continue with its normal fallback handling.
            return null;
        }
    }

    class Program
    {
        static void Main()
        {
            // 4️⃣ Prepare SVG document (any simple SVG that uses text).
            var svg = new SvgDocument();
            svg.Root = new Aspose.Svg.Dom.Svg.SvgSvgElement(svg);
            var text = new Aspose.Svg.Dom.Svg.SvgTextElement(svg)
            {
                X = new[] { "10" },
                Y = new[] { "30" },
                TextContent = "Hello"
            };
            svg.Root.AppendChild(text);

            // 5️⃣ Configure font handling.
            var fontsSettings = new FontsSettings();
            fontsSettings.SetFontsLookupFolder(@"C:\Windows\Fonts");   // folder with system fonts
            fontsSettings.FontMatcher = new LoggingFontMatcher();    // plug our matcher

            // 6️⃣ Render the SVG (the matcher will be invoked for each glyph).
            var renderer = new SvgRenderer(svg);
            renderer.Settings.Fonts = fontsSettings;
            renderer.RenderToFile("output.png");
        }
    }
}
