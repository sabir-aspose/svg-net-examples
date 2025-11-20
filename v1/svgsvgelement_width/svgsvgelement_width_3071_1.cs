using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.DataTypes;           // SVGAnimatedLength

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var document = new SVGDocument("sample.svg");

        // The root <svg> element is exposed as SVGSVGElement
        SVGSVGElement rootSvg = (SVGSVGElement)document.RootElement;

        // Read the width attribute via the Width property
        SVGAnimatedLength width = rootSvg.Width;

        // Show the raw value and its string representation
        Console.WriteLine($"Width (base value): {width.BaseVal.Value} {width.BaseVal.UnitType}");
        Console.WriteLine($"Width as string: {width.ToString()}");
    }
}
