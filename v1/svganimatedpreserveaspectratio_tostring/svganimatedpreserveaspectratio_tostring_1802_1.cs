using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedPreserveAspectRatio

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG that contains a preserveAspectRatio attribute)
        var document = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var root = document.RootElement;

        // The PreserveAspectRatio property is of type SVGAnimatedPreserveAspectRatio
        SVGAnimatedPreserveAspectRatio par = root.PreserveAspectRatio;

        // Convert the animated value to a readable string
        string parText = par.ToString();

        Console.WriteLine($"PreserveAspectRatio = {parText}");
    }
}
