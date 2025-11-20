using System;
using Aspose.Svg.Drawing;          // ITrueTypeFont lives in this namespace
using Aspose.Svg;                  // Core SVG types (e.g., SvgDocument)

class Program
{
    static void Main()
    {
        // Load an SVG that references a TrueType font (any SVG will do)
        var doc = new SvgDocument("sample.svg");

        // The document’s FontCollection gives access to the embedded fonts.
        // Here we pick the first TrueType font just to demonstrate the API.
        ITrueTypeFont ttFont = null;
        foreach (var font in doc.Fonts)
        {
            if (font is ITrueTypeFont tf) { ttFont = tf; break; }
        }

        if (ttFont == null)
        {
            Console.WriteLine("No TrueType font found in the SVG.");
            return;
        }

        // Ask for the descent at a particular font size (e.g., 14 points)
        float fontSize = 14f;
        float descent = ttFont.GetDescent(fontSize);

        Console.WriteLine($"Descent of \"{ttFont.FullFontName}\" at {fontSize}pt = {descent} points");
    }
}
