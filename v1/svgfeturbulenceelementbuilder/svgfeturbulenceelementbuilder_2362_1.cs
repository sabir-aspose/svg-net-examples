using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SVGDocument();

        // 2. Build a <feTurbulence> element
        var turbBuilder = new SVGFETurbulenceElementBuilder()
            // set the baseFrequency attribute (X Y)
            .Attribute("baseFrequency", "0.02 0.05")
            // set the type of turbulence (turbulence or fractalNoise)
            .Attribute("type", "turbulence")
            // optional: number of octaves
            .Attribute("numOctaves", "3")
            // optional: add a small script that logs when the filter is applied
            .AddScript(script =>
            {
                // the script element builder exposes a Content method (inherited)
                script.Content("console.log('feTurbulence executed');");
            });

        // 3. Build the concrete element
        SVGFETurbulenceElement turbElement = turbBuilder.Build();

        // 4. Create a <filter> element and attach the turbulence primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Attribute("id", "myTurbulence")
            .AddChild(turbBuilder);   // Add the built <feTurbulence> as a child

        SVGFilterElement filter = filterBuilder.Build();

        // 5. Add the filter to the document’s <defs> section
        var defs = svgDoc.RootElement.GetOrCreateDefs();
        defs.AppendChild(filter);

        // 6. Apply the filter to a simple rectangle so we can see the effect
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "200")
            .Attribute("height", "200")
            .Attribute("fill", "lightblue")
            .Attribute("filter", "url(#myTurbulence)");

        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // 7. Save the SVG file
        svgDoc.Save("TurbulenceExample.svg");
    }
}
