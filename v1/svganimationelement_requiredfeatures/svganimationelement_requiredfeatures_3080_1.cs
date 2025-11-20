using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVGDocument, SVGElement, etc.
using Aspose.Svg.Dom.Svg;      // SVGAnimationElement, SVGStringList

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <animate> element.
        var doc = new SVGDocument("animation.svg");

        // Find the first animation element (could be <animate>, <animateTransform>, …)
        SVGAnimationElement anim = doc.GetElementsByTagName("animate")[0] as SVGAnimationElement;
        if (anim == null)
        {
            Console.WriteLine("No animation element found.");
            return;
        }

        // Access the RequiredFeatures list.
        SVGStringList features = anim.RequiredFeatures;

        // The list may be empty – the attribute was not present.
        if (features.Count == 0)
        {
            Console.WriteLine("The animation does not declare any required features.");
        }
        else
        {
            Console.WriteLine("Required features for this animation:");
            foreach (string f in features)
                Console.WriteLine($"  • {f}");
        }
    }
}
