using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feDistantLight> element with azimuth = 60° and elevation = 45°.
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
                                      .Azimuth(60)      // direction of the light
                                      .Elevation(45);   // height of the light

        // 3. Materialise the element inside the document.
        SVGFEDistantLightElement distantLight = distantLightBuilder.Build(doc);

        // 4. (Optional) Inspect the generated values.
        Console.WriteLine($"Azimuth set on element: {distantLight.Azimuth}");

        // 5. Add the element to a filter (so the example is complete).
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(distantLight);
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG – you will see a filter that contains the <feDistantLight>.
        doc.Save("DistantLightExample.svg");
    }
}
