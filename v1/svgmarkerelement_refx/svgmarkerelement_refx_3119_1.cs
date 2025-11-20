using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <marker> element (id="myMarker")
        using (var document = new SVGDocument("marker-example.svg"))
        {
            // 2. Find the marker element by its id
            var marker = (SVGMarkerElement)document.GetElementById("myMarker");
            if (marker == null)
            {
                Console.WriteLine("Marker not found.");
                return;
            }

            // 3. Access the RefX animated length
            SVGAnimatedLength animatedRefX = marker.RefX;

            // 4. The static (base) value holds the actual number and its unit
            SVGLength baseRefX = animatedRefX.BaseVal;

            // 5. Print the value
            Console.WriteLine($"refX = {baseRefX.Value} {baseRefX.UnitType}");
            // Example output: 5 Px
        }
    }
}
