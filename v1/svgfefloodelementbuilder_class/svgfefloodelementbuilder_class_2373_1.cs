using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SvgDocument();

        // 2. Create a <filter> element that will hold the flood primitive
        var filterBuilder = new SVGFilterElementBuilder();
        filterBuilder.SetAttribute("id", "redFlood");

        // 3. Build the <feFlood> element
        var floodBuilder = new SVGFEFloodElementBuilder();

        // Set the flood colour and opacity (attributes are part of the generic builder API)
        floodBuilder.SetAttribute("flood-color", "#ff0000");   // solid red
        floodBuilder.SetAttribute("flood-opacity", "0.7");    // 70 % opacity

        // Optional: attach a small script to the element (demonstrates AddScript)
        floodBuilder.AddScript(
            "this.setAttribute('flood-color', '#00ff00');"); // change to green at runtime

        // 4. Assemble the filter: <filter> → <feFlood>
        filterBuilder.AddChild(floodBuilder);

        // 5. Add the filter definition to <defs>
        var defsBuilder = new SVGDefsElementBuilder();
        defsBuilder.AddChild(filterBuilder);
        doc.RootElement.AddChild(defsBuilder);

        // 6. Create a rectangle that uses the filter
        var rectBuilder = new SVGRectElementBuilder();
        rectBuilder.SetAttribute("x", "10")
                   .SetAttribute("y", "10")
                   .SetAttribute("width", "180")
                   .SetAttribute("height", "180")
                   .SetAttribute("fill", "blue")
                   .SetAttribute("filter", "url(#redFlood)");

        doc.RootElement.AddChild(rectBuilder);

        // 7. Save the SVG
        doc.Save("FloodFilterExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
