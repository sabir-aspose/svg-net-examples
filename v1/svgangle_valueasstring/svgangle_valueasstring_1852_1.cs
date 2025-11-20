using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <rect> with a rotate transform.
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 3. The rotate part of the transform is exposed as an SVGAngle.
        //    (For simplicity we assume the transform list contains a single rotate.)
        var rotate = rect.Transform.BaseVal[0] as SVGRotate;   // SVGRotate derives from SVGTransform
        SVGAngle angle = rotate.Angle;                        // Angle is an SVGAngle instance

        // 4. Read the current angle as a string.
        Console.WriteLine("Original angle string: " + angle.ValueAsString); // e.g. "30deg"

        // 5. Change the angle by assigning a new string value.
        //    This automatically updates Value (degrees) and UnitType.
        angle.ValueAsString = "90rad";

        // 6. Verify the numeric value (in degrees) after the change.
        Console.WriteLine("Numeric value (degrees): " + angle.Value); // converted to degrees

        // 7. Save the modified SVG.
        doc.Save("output.svg");
    }
}
