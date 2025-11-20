using Aspose.Svg;
using Aspose.Svg.Builder;

class MarkerDemo
{
    static void Main()
    {
        // 1. Create a builder for a <marker> element.
        var markerBuilder = new SVGMarkerElementBuilder()
            // 2. Set the markerUnits to userSpaceOnUse.
            .MarkerUnits(MarkerUnits.UserSpaceOnUse)          // <-- uses the constant internally
            // 3. Define the viewport of the marker.
            .MarkerWidth(12, LengthType.Px)
            .MarkerHeight(12, LengthType.Px);

        // 4. Build the actual SVGMarkerElement instance.
        SVGMarkerElement marker = markerBuilder.Build();

        // 5. Verify the value that was set.
        //    MarkerUnits is an SVGAnimatedEnumeration; its BaseVal holds the ushort code.
        ushort unitsCode = marker.MarkerUnits.BaseVal;
        System.Console.WriteLine($"markerUnits code = {unitsCode}");   // prints 2 (the value of SVG_MARKERUNITS_USERSPACEONUSE)

        // (Optional) You could now attach this marker to a path, line, etc.
        // The example stops here because only the documented API members are used.
    }
}
