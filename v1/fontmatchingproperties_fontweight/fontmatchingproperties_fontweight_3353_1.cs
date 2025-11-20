using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;

namespace SvgFontWeightDemo
{
    // 1️⃣ Custom matcher that inspects FontWeight
    public class LoggingFontMatcher : FontMatcher
    {
        // Called when the renderer cannot find a suitable font in the lookup folders
        public override object MatchFontFallback(FontMatchingProperties props, int charCode)
        {
            // FontWeight is an int (e.g., 400 = normal, 700 = bold)
            int weight = props.FontWeight;
            Console.WriteLine($"Requested char 0x{charCode:X4} with font weight {weight}");

            // For the demo we do not provide a real fallback font → return null
            return null;
        }
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Prepare font settings and attach the custom matcher
            FontsSettings fontsSettings = new FontsSettings();
            fontsSettings.FontMatcher = new LoggingFontMatcher();

            // (optional) tell the SDK where to look for fonts
            fontsSettings.SetFontsLookupFolder(@"C:\Windows\Fonts");

            // 3️⃣ Load an SVG document – the renderer will invoke our matcher if needed
            var document = new Aspose.Svg.SvgDocument("sample.svg", fontsSettings);

            // At this point, when the document is rendered, the console will show the
            // weight values that the renderer queried via FontMatchingProperties.FontWeight.
            // Rendering code (e.g., SvgRenderer) is omitted because it is outside the
            // provided context.
        }
    }
}
