using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with <feConvolveMatrix>.
        //    (Assume the file has a filter element with id="myFilter".)
        var svgDoc = new SVGDocument("input.svg");

        // 2. Get the <filter> element by its id.
        var filter = svgDoc.GetElementById("myFilter") as SVGFilterElement;
        if (filter == null)
        {
            Console.WriteLine("Filter element not found.");
            return;
        }

        // 3. The first child of the filter is the <feConvolveMatrix> primitive.
        //    ChildNodes is a live collection of the element’s children.
        var convolve = filter.ChildNodes[0] as SVGFEConvolveMatrixElement;
        if (convolve == null)
        {
            Console.WriteLine("<feConvolveMatrix> element not found.");
            return;
        }

        // 4. Read the 'in' attribute via the In1 property.
        //    In1 is an SVGAnimatedString – its BaseVal holds the actual string value.
        SVGAnimatedString inAttr = convolve.In1;
        Console.WriteLine($"feConvolveMatrix 'in' attribute = {inAttr.BaseVal}");
    }
}
