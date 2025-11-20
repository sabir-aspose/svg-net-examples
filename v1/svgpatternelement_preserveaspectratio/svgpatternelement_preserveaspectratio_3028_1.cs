using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Load an existing SVG that contains a <pattern id="myPattern"> element
        using (var document = new SVGDocument("input.svg"))
        {
            // Find the pattern element (by id in this case)
            var pattern = (SVGPatternElement)document.GetElementById("myPattern");

            // ----- Read the current preserveAspectRatio -----
            SVGAnimatedPreserveAspectRatio animated = pattern.PreserveAspectRatio;
            SVGPreserveAspectRatio current = animated.BaseVal;

            Console.WriteLine("Current preserveAspectRatio: " + current.ToString());

            // ----- Change it -----
            // Align the pattern to the centre and use the “slice” rule
            current.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMID;
            current.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE;

            // Save the modified SVG
            document.Save("output.svg");
        }
    }
}
