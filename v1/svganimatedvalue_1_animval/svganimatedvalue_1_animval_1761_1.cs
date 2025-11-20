using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedValue<T>

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument(@"example.svg");

        // 2. Get the root <svg> element
        var root = doc.RootElement;               // type: SVGSVGElement

        // 3. The 'opacity' attribute is an SVGAnimatedNumber
        SVGAnimatedNumber opacity = root.Opacity; // property type defined by Aspose.SVG

        // 4. Read the static (base) value
        double baseOpacity = opacity.BaseVal;     // value before any animation

        // 5. Read the current animated value
        double animOpacity = opacity.AnimVal;     // animated value or same as BaseVal

        // 6. Output the results
        Console.WriteLine($"Base opacity : {baseOpacity}");
        Console.WriteLine($"Current (Anim) opacity : {animOpacity}");
    }
}
