using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Get the root <svg> element
        var root = doc.RootElement;               // type: SVGSVGElement (inherits Element)

        // 3. Set some attributes on the root element
        root.SetAttribute("width",  "200");        // creates/updates width="200"
        root.SetAttribute("height", "200");        // creates/updates height="200"
        root.SetAttribute("viewBox", "0 0 200 200");

        // 4. Add a simple child element – a red circle
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "100");
        circle.SetAttribute("cy", "100");
        circle.SetAttribute("r",  "80");
        circle.SetAttribute("fill", "red");
        root.AppendChild(circle);

        // 5. Save the SVG to a file
        doc.Save("output.svg");
        Console.WriteLine("SVG file created: output.svg");
    }
}
