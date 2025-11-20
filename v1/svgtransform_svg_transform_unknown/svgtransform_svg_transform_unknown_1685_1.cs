using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // contains SVGTransform and its constants

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Get the first <g> element that has a transform attribute
        var gElement = doc.RootElement.GetElementsByTagName("g")[0] as SVGGraphicsElement;
        if (gElement == null) return;

        // The transform list is stored in the "transform" attribute
        var transformList = gElement.Transform.BaseVal;   // SVGTransformList

        foreach (SVGTransform tr in transformList)
        {
            // Detect an unknown/invalid transform type
            if (tr.Type == SVGTransform.SVG_TRANSFORM_UNKNOWN)
            {
                Console.WriteLine("Found an unknown transform: " + tr.ToString());
            }
            else
            {
                Console.WriteLine($"Transform type {tr.Type} – matrix: {tr.Matrix}");
            }
        }
    }
}
