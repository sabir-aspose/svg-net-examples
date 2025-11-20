using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class MarkerOrientDemo
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <marker> element.
        var marker = (SVGMarkerElement)doc.CreateElementNS(SVGNamespace.SVG, "marker");
        marker.SetAttribute("id", "arrow");
        marker.MarkerWidth.BaseVal.Value = 10;
        marker.MarkerHeight.BaseVal.Value = 10;
        doc.RootElement.AppendChild(marker);

        // 3. Inspect the default orientation (should be AUTO).
        ushort current = marker.OrientType.BaseVal.Value;
        Console.WriteLine($"Default orient type = {current} (auto = {SVGMarkerElement.SVG_MARKER_ORIENT_AUTO})");

        // 4. Change orientation to a fixed angle (45 degrees).
        var angle = doc.CreateSVGAngle();
        angle.Value = 45;               // 45°
        angle.Unit = AngleUnits.Degrees; // optional – default is degrees
        marker.SetOrientToAngle(angle);

        // 5. Verify the change.
        current = marker.OrientType.BaseVal.Value;
        Console.WriteLine($"After SetOrientToAngle: orient type = {current} (angle = {SVGMarkerElement.SVG_MARKER_ORIENT_ANGLE})");

        // 6. Switch back to automatic orientation.
        marker.SetOrientToAuto();
        current = marker.OrientType.BaseVal.Value;
        Console.WriteLine($"After SetOrientToAuto: orient type = {current} (auto = {SVGMarkerElement.SVG_MARKER_ORIENT_AUTO})");
    }
}
