using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Add a simple rectangle so we have an element to style
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        doc.Root.AppendChild(rect);

        // 3. Access the style object of the rectangle.
        //    The Style property implements ICSS2Properties.
        if (rect.Style is ICSS2Properties css2)
        {
            // 4. Set the cue‑after property – play a short sound after the rect.
            css2.CueAfter = "url('click.wav')";
        }

        // 5. Save the SVG (the cue‑after attribute will appear in the style attribute)
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with cue-after set.");
    }
}
