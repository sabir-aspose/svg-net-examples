using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <radialGradient> element.
        var doc = new SVGDocument("gradient.svg");

        // 2. Find the first radialGradient element in the document.
        //    (you could also use GetElementById if the gradient has an id)
        SVGRadialGradientElement radial = null;
        foreach (var node in doc.RootElement.GetElementsByTagName("radialGradient"))
        {
            radial = node as SVGRadialGradientElement;
            if (radial != null) break;
        }

        if (radial == null)
        {
            Console.WriteLine("No <radialGradient> element found.");
            return;
        }

        // 3. Read the 'fr' attribute via the Fr property.
        //    Fr is an SVGAnimatedLength – we use BaseVal to get the static value.
        SVGAnimatedLength frAnimated = radial.Fr;
        SVGLength frLength = frAnimated.BaseVal;

        // 4. Output the focal radius and its unit.
        Console.WriteLine($"fr (focal radius) = {frLength.Value}{frLength.UnitType}");
        // Example output: fr (focal radius) = 30px
    }
}
