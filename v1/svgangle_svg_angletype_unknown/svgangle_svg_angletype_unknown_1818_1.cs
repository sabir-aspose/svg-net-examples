using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Walk through all elements that may contain an angle.
        // For the demo we just look at the root element's "rotate" transform,
        // but the same logic works for any SVGAngle you obtain from the DOM.
        foreach (SvgElement elem in doc.GetElementsByTagName("*"))
        {
            // The Transform property gives access to the transform list.
            // Each transform that is a rotation exposes an SVGAngle via its Angle property.
            foreach (var tr in elem.Transform.BaseVal)
            {
                // Only interested in rotate transforms
                if (tr is SvgRotateTransform rotate)
                {
                    SVGAngle angle = rotate.Angle;               // the angle object
                    ushort unit = angle.UnitType;                // current unit type

                    if (unit == SVGAngle.SVG_ANGLETYPE_UNKNOWN)
                    {
                        Console.WriteLine($"Element <{elem.TagName}> has an UNKNOWN angle unit.");
                        // You cannot set a value here – the angle is invalid.
                    }
                    else
                    {
                        // Normal handling – the value is always stored in degrees.
                        Console.WriteLine(
                            $"Element <{elem.TagName}> rotates {angle.Value}° (unit type = {unit}).");
                    }
                }
            }
        }
    }
}
