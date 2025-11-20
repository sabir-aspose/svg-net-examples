using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an <feColorMatrix> filter.
        var doc = new SVGDocument("filter-example.svg");

        // 2. Find the filter element (by id, tag, etc.).
        //    Here we assume the <filter> element has id="myFilter".
        var filter = doc.GetElementById("myFilter") as SVGFilterElement;
        if (filter == null)
        {
            Console.WriteLine("Filter not found.");
            return;
        }

        // 3. Inside the filter, locate the <feColorMatrix> primitive.
        //    For simplicity we take the first child of type SVGFEColorMatrixElement.
        var feColorMatrix = filter.FirstChild as SVGFEColorMatrixElement;
        if (feColorMatrix == null)
        {
            Console.WriteLine("<feColorMatrix> not found.");
            return;
        }

        // 4. Read the Height property (SVGAnimatedLength) and output its base value.
        //    The animated length exposes a BaseVal property that holds the actual length.
        var height = feColorMatrix.Height;               // SVGAnimatedLength
        var baseLength = height.BaseVal;                 // SVGLength
        Console.WriteLine($"feColorMatrix height = {baseLength.Value}{baseLength.Unit}");
    }
}
