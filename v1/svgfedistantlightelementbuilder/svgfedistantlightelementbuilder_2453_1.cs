using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <feDistantLight> element:
        //    – azimuth 45° (light coming from the top‑right)
        //    – elevation 60° (light high above the plane)
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
                                      .Azimuth(45)          // sets azimuth attribute
                                      .Elevation(60);       // sets elevation attribute

        // 3. Create the parent <feDiffuseLighting> element and attach the light
        var diffuseLighting = new SVGFECompositeElementBuilder()
                                  .Operator(CompositeOperator.Over)   // just an example operator
                                  .AddChild(distantLightBuilder)      // attach the light element
                                  .Build(doc);                         // creates the element in the document

        // 4. Add a simple filter that contains the lighting primitive
        var filter = new SVGFilterElementBuilder()
                         .PrimitiveUnits(CoordinateUnits.ObjectBoundingBox)
                         .AddChild(diffuseLighting)   // add the lighting primitive to the filter
                         .Build(doc);

        // 5. Apply the filter to a rectangle (for demonstration)
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("orange")
                       .Filter($"url(#{filter.Id})")
                       .Build(doc);

        // 6. Save the SVG
        doc.Save("DistantLightExample.svg");
    }
}
