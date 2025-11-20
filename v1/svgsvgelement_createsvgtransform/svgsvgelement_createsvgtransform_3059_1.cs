using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Dom;            // SVGDocument, SVGSVGElement
using Aspose.Svg.DataTypes;      // SVGTransform, SVGTransformList

class Program
{
    static void Main()
    {
        // Load any SVG (the document is only needed to get the root <svg> element)
        var doc = new SVGDocument("sample.svg");
        SVGSVGElement svgRoot = doc.RootElement;   // type: SVGSVGElement

        // 1. Create a fresh transform (identity matrix)
        SVGTransform tr = svgRoot.CreateSVGTransform();

        // 2. Turn it into a translation of (40, 80)
        tr.SetTranslate(40f, 80f);

        // 3. Show its type and string representation
        Console.WriteLine($"Transform type: {tr.Type}");   // SVG_TRANSFORM_MATRIX = 0
        Console.WriteLine($"Transform value: {tr}");

        // 4. (optional) add the transform to a list and assign it to an element
        var list = new SVGTransformList();
        list.AppendItem(tr);
        // e.g. apply to the root element
        svgRoot.Transform = list;

        // Save the modified SVG (if you want to see the effect)
        doc.Save("output.svg");
    }
}
