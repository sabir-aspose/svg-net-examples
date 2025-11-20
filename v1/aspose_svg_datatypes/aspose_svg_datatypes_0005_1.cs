using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        Document doc = new Document("sample.svg");

        // 2. Find the first element that has a transform attribute.
        //    (Here we simply take the first child of the root.)
        SvgElement element = doc.RootElement.FirstChild as SvgElement;
        if (element == null) return;

        // 3. Get the transform list – the DOM returns an SVGTransformList object.
        SVGTransformList transforms = element.GetAttribute("transform") as SVGTransformList;
        if (transforms == null)
        {
            Console.WriteLine("No transform attribute on the element.");
            return;
        }

        // 4. Print the whole list (uses SVGTransformList.ToString())
        Console.WriteLine("Transform list: " + transforms.ToString());

        // 5. Iterate over each SVGTransform and show its type.
        foreach (SVGTransform t in transforms)
        {
            // The Type property returns one of the SVG_TRANSFORM_* constants.
            Console.WriteLine($" - Transform type code: {t.Type}");
        }
    }
}
