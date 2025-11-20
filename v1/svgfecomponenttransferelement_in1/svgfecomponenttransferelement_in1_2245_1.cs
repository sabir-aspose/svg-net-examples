using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feComponentTransfer> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <feComponentTransfer> element in the document
        var feComponentTransfer = doc.GetElementsByTagName("feComponentTransfer")[0]
                                    as SVGFEComponentTransferElement;

        if (feComponentTransfer != null)
        {
            // The In1 property returns an SVGAnimatedString.
            // Its BaseVal (or AnimVal) holds the actual string value.
            // Here we simply output the current value.
            Console.WriteLine("feComponentTransfer 'in' attribute = " +
                              feComponentTransfer.In1.BaseVal);
        }
        else
        {
            Console.WriteLine("<feComponentTransfer> element not found.");
        }
    }
}
