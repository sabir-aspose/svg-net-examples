using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the <marker> element (assume it has id="myMarker").
        SVGMarkerElement marker = (SVGMarkerElement)doc.GetElementById("myMarker");
        if (marker == null)
        {
            Console.WriteLine("Marker element not found.");
            return;
        }

        // 3. The MarkerUnits property returns an SVGAnimatedEnumeration.
        //    Its BaseVal holds the numeric enumeration value (ushort).
        ushort unitsValue = marker.MarkerUnits.BaseVal;

        // 4. Compare with the UNKNOWN constant.
        if (unitsValue == SVGMarkerElement.SVG_MARKERUNITS_UNKNOWN)
        {
            Console.WriteLine("The markerUnits attribute is unknown or invalid.");
        }
        else if (unitsValue == SVGMarkerElement.SVG_MARKERUNITS_USERSPACEONUSE)
        {
            Console.WriteLine("markerUnits = userSpaceOnUse");
        }
        else if (unitsValue == SVGMarkerElement.SVG_MARKERUNITS_STROKEWIDTH)
        {
            Console.WriteLine("markerUnits = strokeWidth");
        }
        else
        {
            // This branch should never be hit because the only defined values are the three above.
            Console.WriteLine($"Unexpected markerUnits value: {unitsValue}");
        }
    }
}
