using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feComponentTransfer> element
        var doc = new SVGDocument("filter-example.svg");

        // Find the first <feComponentTransfer> element in the document
        var fe = doc.GetElementsByTagName("feComponentTransfer")[0] as SVGFEComponentTransferElement;
        if (fe == null)
        {
            Console.WriteLine("<feComponentTransfer> not found.");
            return;
        }

        // Read the Height attribute (SVGAnimatedLength)
        SVGAnimatedLength heightAnim = fe.Height;

        // The animated length exposes its base value; print it
        // (BaseVal is the static value, AnimVal would contain the animated value if any)
        Console.WriteLine($"Height attribute: {heightAnim.BaseVal.Value} {heightAnim.BaseVal.UnitType}");
    }
}
