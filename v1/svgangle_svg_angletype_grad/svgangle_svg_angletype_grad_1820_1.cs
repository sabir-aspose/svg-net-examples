using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Drawing;   // for Unit.FromGradians

class Program
{
    static void Main()
    {
        // 1️⃣ Build a simple SVG string – rotate the rectangle by 120 grads.
        string svgContent =
        @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
            <rect x='50' y='50' width='100' height='100' fill='orange'
                  transform='rotate(120grad 100 100)'/>
          </svg>";

        // 2️⃣ Load the SVG document.
        using (var doc = new SVGDocument())
        {
            doc.LoadSvg(svgContent);

            // The rectangle is the first child of the root <svg> element.
            var rect = (SVGRectElement)doc.RootElement.FirstChild;

            // 3️⃣ Access the rotation angle via the Transform property.
            //    (Aspose.SVG exposes the angle as an SVGAngle object.)
            SVGAngle angle = rect.Transform.Rotate.Angle;

            // 4️⃣ Output the stored values.
            Console.WriteLine($"Angle value (degrees)          : {angle.Value}");
            Console.WriteLine($"Angle value in specified units : {angle.ValueInSpecifiedUnits}");
            Console.WriteLine($"Angle string as stored         : {angle.ValueAsString}");
            Console.WriteLine($"Unit type (numeric)            : {angle.UnitType}");

            // 5️⃣ Detect whether the angle was supplied in grads.
            if (angle.UnitType == SVGAngle.SVG_ANGLETYPE_GRAD)
                Console.WriteLine("The angle is expressed in gradians (grad).");
            else
                Console.WriteLine("The angle uses a different unit.");
        }
    }
}
