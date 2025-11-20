using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains <feTurbulence>
        var turbulence = new SVGFETurbulenceElementBuilder()
            .Attribute("type", "fractalNoise")          // corresponds to Type
            .Attribute("baseFrequency", "0.05 0.05")    // BaseFrequencyX/Y
            .Attribute("numOctaves", "3")               // NumOctaves
            .Attribute("result", "turb")                // name of the output
            .Build();

        var filter = new SVGFilterElementBuilder()
            .Attribute("id", "myFilter")
            .AddChild(turbulence)                       // insert <feTurbulence>
            .Build();

        // 3. Add the filter to the document's <defs>
        doc.RootElement.AppendChild(filter);

        // 4. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "200")
            .Attribute("height", "200")
            .Attribute("fill", "steelblue")
            .Attribute("filter", "url(#myFilter)")      // apply the filter
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("TurbulenceExample.svg");
    }
}
