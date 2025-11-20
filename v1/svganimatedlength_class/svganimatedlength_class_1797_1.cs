using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAnimatedLength, SVGLength
using Aspose.Svg.Drawing;    // Unit

class Program
{
    static void Main()
    {
        // Load a simple SVG file (or create one on‑the‑fly)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element exposes its width as an SVGAnimatedLength
        SVGAnimatedLength width = doc.RootElement.Width;

        // Show the original (static) value
        Console.WriteLine("Base width : " + width.BaseVal);
        // Show the current animated value (same as BaseVal when no animation)
        Console.WriteLine("Anim width : " + width.AnimVal);

        // Change the static width to 50 mm
        width.BaseVal = new SVGLength(Unit.FromMillimeters(50));

        // Verify the change
        Console.WriteLine("New Base width : " + width.BaseVal);
        Console.WriteLine("Object as string: " + width.ToString());

        // Clean up
        doc.Dispose();
    }
}
