using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class MarkerOrientDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Build a <marker> element.
        //    The builder lets us set the orient attribute safely.
        var markerBuilder = new SVGMarkerElementBuilder(document)
                                .Width(10)               // marker width
                                .Height(10)              // marker height
                                .Orient(SVGMarkerElement.SVG_MARKER_ORIENT_AUTO); // orient="auto"

        // Build the element and add it to the <defs> section.
        var defs   = document.CreateElementNS(SVGNamespace.SVG, "defs") as SVGDefsElement;
        document.Root.AppendChild(defs);
        var marker = markerBuilder.Build();
        defs.AppendChild(marker);

        // 3. Read the orientation type of the created marker.
        //    OrientType is an SVGAnimatedEnumeration – its BaseVal holds the ushort constant.
        ushort orientType = marker.OrientType.BaseVal;

        // 4. React to the value.
        if (orientType == SVGMarkerElement.SVG_MARKER_ORIENT_AUTO)
        {
            System.Console.WriteLine("Marker orientation: auto");
        }
        else if (orientType == SVGMarkerElement.SVG_MARKER_ORIENT_ANGLE)
        {
            System.Console.WriteLine("Marker orientation: explicit angle");
            // You could also read the angle value:
            // double angle = marker.OrientAngle.BaseVal.Value;
        }
        else if (orientType == SVGMarkerElement.SVG_MARKER_ORIENT_UNKNOWN)
        {
            System.Console.WriteLine("Marker orientation is unknown or invalid.");
        }

        // (Optional) Save the SVG to verify the result.
        document.Save("marker-orient-demo.svg");
    }
}
