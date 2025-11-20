using System;
using Aspose.Svg.Builder;          // Namespace that contains DominantBaseline
using Aspose.Svg;                  // General Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Choose the baseline you need
        DominantBaseline baseline = DominantBaseline.Alphabetic;

        // Convert the enum value to the SVG keyword (lower‑case as required by SVG)
        string svgBaseline = baseline.ToString().ToLowerInvariant(); // "alphabetic"

        // Create a simple SVG document with a single <text> element
        var doc = new SvgDocument();
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "50");
        text.SetAttribute("y", "50");
        text.SetAttribute("dominant-baseline", svgBaseline); // apply the enum value
        text.TextContent = "Hello, Aspose.SVG!";

        // Add the text node to the root <svg> element
        doc.RootElement.AppendChild(text);

        // Save the SVG (you can change the path as needed)
        doc.Save("output.svg");
        Console.WriteLine($"SVG saved with dominant-baseline=\"{svgBaseline}\"");
    }
}
