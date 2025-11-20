using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <rect> element with a drag‑start event handler
        var rectBuilder = doc.RootElement
            .CreateElement("rect")
            .SetAttribute("x", "10")
            .SetAttribute("y", "10")
            .SetAttribute("width", "100")
            .SetAttribute("height", "50")
            .SetAttribute("fill", "steelblue")
            // Add the ondragstart attribute (JavaScript alert for demo)
            .OnDragStart("function(evt){ alert('Drag started!'); }");

        // Append the built rectangle to the SVG root
        doc.RootElement.AppendChild(rectBuilder.Build());

        // Save the SVG to a file
        doc.Save("drag-start-example.svg", new SvgSaveOptions(SvgSaveType.Svg));
        Console.WriteLine("SVG file created.");
    }
}
