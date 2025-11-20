using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFEConvolveMatrixElement lives here
using Aspose.Svg.Dom;              // for SVGDocument

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feConvolveMatrix> filter.
        using (var doc = new SVGDocument("input.svg"))
        {
            // Find the first <feConvolveMatrix> element (if any).
            var convolve = doc.GetElementsByTagName("feConvolveMatrix")[0] 
                           as SVGFEConvolveMatrixElement;

            if (convolve == null)
            {
                Console.WriteLine("No <feConvolveMatrix> element found.");
                return;
            }

            // The EdgeMode property is an SVGAnimatedEnumeration.
            // Its .BaseVal gives the numeric value (ushort).
            ushort mode = convolve.EdgeMode.BaseVal;

            // Compare with the known constants.
            if (mode == SVGFEConvolveMatrixElement.SVG_EDGEMODE_NONE)
                Console.WriteLine("edgeMode = none");
            else if (mode == SVGFEConvolveMatrixElement.SVG_EDGEMODE_WRAP)
                Console.WriteLine("edgeMode = wrap");
            else if (mode == SVGFEConvolveMatrixElement.SVG_EDGEMODE_UNKNOWN)
                Console.WriteLine("edgeMode is unknown / unsupported");
            else
                Console.WriteLine($"edgeMode has an unexpected value: {mode}");
        }
    }
}
