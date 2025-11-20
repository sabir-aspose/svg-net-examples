using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for Unit.FromDegrees
using Aspose.Svg.Dom;       // for SVGAngle

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <marker> element with a 45‑degree orientation
        var marker = new SVGMarkerElementBuilder(doc)
                         .Id("myMarker")
                         .MarkerWidth(10)
                         .MarkerHeight(10)
                         .RefX(5)
                         .RefY(5)
                         // Set orient to a concrete angle (45°)
                         .Orient(45, AngleUnits.Degrees)
                         .Build();

        // 3. Add the marker to the document’s <defs> section
        doc.RootElement.AppendChild(marker);

        // 4. Read back the orientation angle via OrientAngle
        //    (returns SVGAnimatedAngle → SVGAngle → value in degrees)
        SVGAnimatedAngle animatedAngle = marker.OrientAngle;
        SVGAngle angle = animatedAngle.BaseVal;   // the static (base) value
        double degrees = angle.Value;             // value expressed in the unit set earlier

        System.Console.WriteLine($"Marker orient angle = {degrees} degrees");

        // (Optional) Save the SVG to see the marker in the file
        doc.Save("marker_example.svg");
    }
}
