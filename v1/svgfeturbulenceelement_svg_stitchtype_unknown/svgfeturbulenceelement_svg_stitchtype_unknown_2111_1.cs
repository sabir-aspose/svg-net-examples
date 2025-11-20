using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <feTurbulence> element.
        using (SvgDocument doc = new SvgDocument("turbulence.svg"))
        {
            // Assume the <feTurbulence> element has id="myTurb".
            var turb = (SVGFETurbulenceElement)doc.GetElementById("myTurb");

            // Read the current stitchTiles value.
            ushort stitchValue = turb.StitchTiles.BaseVal;   // BaseVal holds the ushort enum.

            // Detect an unknown / invalid value.
            if (stitchValue == SVGFETurbulenceElement.SVG_STITCHTYPE_UNKNOWN)
            {
                Console.WriteLine("The <feTurbulence> element has an unknown stitchTiles value.");
            }
            else if (stitchValue == SVGFETurbulenceElement.SVG_STITCHTYPE_NOSTITCH)
            {
                Console.WriteLine("stitchTiles = noStitch");
            }
            else if (stitchValue == SVGFETurbulenceElement.SVG_STITCHTYPE_STITCH)
            {
                Console.WriteLine("stitchTiles = stitch");
            }
        }
    }
}
