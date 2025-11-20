using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        using (var doc = new SVGDocument())
        {
            // 2. Add a root <svg> element (inherits SVGGraphicsElement)
            var root = doc.CreateElement<SvgSvgElement>();
            doc.AppendChild(root);

            // 3. Optionally set a transform attribute (e.g., rotate 45°)
            root.SetAttribute("transform", "rotate(45)");

            // 4. Access members defined on SVGGraphicsElement
            Console.WriteLine($"Base URI: {root.BaseURI}");
            Console.WriteLine($"Child element count: {root.ChildElementCount}");

            // 5. Read the Transform list (SVGAnimatedTransformList)
            var transformList = root.Transform;
            Console.WriteLine($"Transform list has {transformList.NumberOfItems} item(s).");

            // 6. Save the SVG to a file (optional)
            doc.Save("output.svg");
        }
    }
}
