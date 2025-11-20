using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the turbulence primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Attribute("id", "turbulenceFilter")
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "100%")
            .Attribute("height", "100%");

        // 3. Build the <feTurbulence> element
        var turbulenceBuilder = new SVGFETurbulenceElementBuilder()
            // set the most common attributes
            .Attribute("type", "fractalNoise")
            .Attribute("baseFrequency", "0.05")
            .Attribute("numOctaves", "3")
            .Attribute("result", "turb");

        // (optional) add a tiny script block to the primitive
        turbulenceBuilder.AddScript(script =>
        {
            script
                .Attribute("type", "application/ecmascript")
                .AddText("console.log('feTurbulence created');");
        });

        // 4. Attach the turbulence primitive to the filter
        filterBuilder.AddChild(turbulenceBuilder);

        // 5. Add the filter to the document's <defs> section
        doc.RootElement
            .AddChild(new SVGDefsElementBuilder())
            .AddChild(filterBuilder);

        // 6. Use the filter on a simple rectangle
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "200")
            .Attribute("height", "200")
            .Attribute("fill", "lightblue")
            .Attribute("filter", "url(#turbulenceFilter)");

        doc.RootElement.AddChild(rectBuilder);

        // 7. Save the SVG file
        doc.Save("turbulence.svg");
        Console.WriteLine("SVG with feTurbulence saved.");
    }
}
