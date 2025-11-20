using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains TextOrientation
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a simple <text> element
        var text = doc.CreateElement<SvgTextElement>();
        text.SetAttribute("x", "50");
        text.SetAttribute("y", "80");
        text.TextContent = "Hello Aspose.SVG!";
        doc.RootElement.AppendChild(text);

        // 3. Prepare writer options and set the desired orientation
        var options = new SvgWriterOptions
        {
            // Force all glyphs to stay upright when the file is written
            TextOrientation = TextOrientation.Upright
        };

        // 4. Save the SVG file using the options
        doc.Save("output.svg", options);

        Console.WriteLine("SVG saved with TextOrientation = Upright");
    }
}
