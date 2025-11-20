using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <marker> element.
        //    (Replace "marker.svg" with the path to your file.)
        var doc = new SVGDocument("marker.svg");

        // 2. Locate the first <marker> element in the document.
        var marker = doc.RootElement
                        .GetElementsByTagName("marker")[0] as SVGMarkerElement;

        if (marker == null)
        {
            Console.WriteLine("No <marker> element found.");
            return;
        }

        // 3. Obtain the animated preserveAspectRatio object.
        SVGAnimatedPreserveAspectRatio animatedRatio = marker.PreserveAspectRatio;

        // 4. The static (base) value holds the actual settings.
        //    It is an instance of SVGPreserveAspectRatio.
        SVGPreserveAspectRatio ratio = animatedRatio.BaseVal;

        // 5. Read and display the current alignment and meet‑or‑slice mode.
        Console.WriteLine($"Align      : {ratio.Align}");
        Console.WriteLine($"MeetOrSlice: {ratio.MeetOrSlice}");
    }
}
