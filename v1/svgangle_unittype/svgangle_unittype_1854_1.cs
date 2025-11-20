using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a rotated group.
        // <svg xmlns="http://www.w3.org/2000/svg">
        //   <g transform="rotate(45deg)">
        //     <rect width="100" height="50" fill="orange"/>
        //   </g>
        // </svg>
        using (var document = new SVGDocument("sample.svg"))
        {
            // Get the first <g> element.
            var group = (SVGGraphicsElement)document.RootElement.GetElementsByTagName("g")[0];

            // The transform list contains an SVGTransform of type rotate.
            var rotateTransform = group.Transform.BaseVal[0]; // index 0 = rotate
            var angle = rotateTransform.Angle;               // SVGAngle instance

            // Read the unit type.
            ushort unit = angle.UnitType;

            // Show the result.
            Console.WriteLine($"Angle value   : {angle.Value}°");
            Console.WriteLine($"Unit type code: {unit}");

            // Interpret the unit code using the known constants.
            if (unit == SVGAngle.SVG_ANGLETYPE_UNSPECIFIED)
                Console.WriteLine("Unit: unspecified (treated as degrees)");
            else if (unit == SVGAngle.SVG_ANGLETYPE_UNKNOWN)
                Console.WriteLine("Unit: unknown/invalid");
            else
                Console.WriteLine("Unit: other predefined type");
        }
    }
}
