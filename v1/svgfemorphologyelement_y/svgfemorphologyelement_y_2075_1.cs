using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element (the container for filter primitives).
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "morphFilter");
        // Set the 'y' attribute of the filter (vertical offset of the filter region).
        filter.SetAttribute("y", "20");   // value in user‑space units

        // 3. Build an <feMorphology> primitive.
        var morphologyBuilder = new SVGFEMorphologyElementBuilder()
                                    .Operator(MorphologyOperator.Dilate)   // dilate operation
                                    .RadiusX(3)                            // horizontal radius
                                    .RadiusY(3);                           // vertical radius

        SVGFEMorphologyElement feMorph = morphologyBuilder.Build();

        // 4. Append the primitive to the filter and the filter to the SVG root.
        filter.AppendChild(feMorph);
        doc.RootElement.AppendChild(filter);

        // 5. Read back the Y value through the SVGFEMorphologyElement.Y property.
        //    The property returns an SVGAnimatedLength; its BaseVal holds the numeric value.
        SVGAnimatedLength yAnimated = feMorph.Y;
        // The BaseVal is an SVGLength – we can read its Value (in user units).
        double yValue = yAnimated.BaseVal.Value;

        Console.WriteLine($"Filter primitive Y attribute (as seen from SVGFEMorphologyElement.Y): {yValue}");

        // (Optional) Save the SVG to verify the output.
        doc.Save("output.svg");
    }
}
