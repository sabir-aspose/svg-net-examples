using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedValue<T>, SVGLength, etc.

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var svgRoot = (SVGSVGElement)doc.RootElement;

        // The "width" attribute is an animated length:
        //   SVGAnimatedLength inherits SVGAnimatedValue<SVGLength>
        var animatedWidth = svgRoot.Width;   // type: SVGAnimatedLength

        // 1️⃣ Read the base (un‑animated) width
        SVGLength baseWidth = animatedWidth.BaseVal;
        Console.WriteLine($"Base width = {baseWidth.Value} user units");

        // 2️⃣ Change the base width to 200px
        //    (use NewValueSpecifiedUnits to set the unit type explicitly)
        baseWidth.NewValueSpecifiedUnits(
            (ushort)SVGLengthUnitType.SVG_LENGTHTYPE_PX,   // unit = pixels
            200f);                                         // value = 200

        // 3️⃣ Assign the modified length back (optional – BaseVal is a reference,
        //    but assigning makes the intent explicit)
        animatedWidth.BaseVal = baseWidth;

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
