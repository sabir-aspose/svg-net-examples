using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class PitchDemo
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg> element

        // Create a <text> element that we will give a speech pitch
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, world!";

        // The Style property implements ICSS2Properties – set the pitch
        if (text.Style is ICSS2Properties css2)
        {
            css2.Pitch = "high";        // possible values: x-low, low, medium, high, x-high, etc.
        }

        // Add the text to the SVG and save the file
        root.AppendChild(text);
        doc.Save("pitch_example.svg");
        Console.WriteLine("SVG saved with pitch='high'.");
    }
}
