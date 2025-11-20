using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM types (SVGDocument, SVGMarkerElement, …)
using Aspose.Svg.DataTypes;           // SVGAngle type

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG that contains a <marker> element.
        var doc = new SVGDocument("input.svg");

        // 2. Find the marker you want to modify (by id in this example).
        var marker = (SVGMarkerElement)doc.GetElementById("myMarker");
        if (marker == null)
        {
            Console.WriteLine("Marker not found.");
            return;
        }

        // 3. Create an SVGAngle representing the desired rotation.
        //    (The constructor and properties are part of the SVGAngle class.)
        var angle = new SVGAngle();
        angle.Value = 45;                 // 45 degrees
        angle.Unit = SVGAngleUnit.Deg;    // degree unit

        // 4. Apply the angle to the marker.
        marker.SetOrientToAngle(angle);

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
