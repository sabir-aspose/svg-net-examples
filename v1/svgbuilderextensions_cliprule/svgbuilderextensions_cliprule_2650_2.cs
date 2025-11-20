using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Builder.Enums;   // contains the ClipRule enum (if placed in a sub‑namespace)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a rectangle element (the concrete builder type implements
        //    IAttributeSetter & IPresentationAttributeSetter – e.g. SVGRectElementBuilder)
        var rectBuilder = doc.Root()
                             .AddRect(10, 10, 200, 100)   // x, y, width, height
                             .Fill("red");                // set a fill colour

        // 3. Apply the clip‑rule attribute
        rectBuilder.ClipRule(ClipRule.Evenodd);

        // 4. Save the SVG file
        doc.Save("clip-rule-example.svg");
    }
}
