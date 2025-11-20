using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM types (SVGDocument, SVGElement, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains an <animate> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first animation element (e.g., <animate>).
        //    GetElementsByTagName is a standard DOM method.
        var animElem = (SVGAnimationElement)doc.RootElement
                                               .GetElementsByTagName("animate")[0];

        // 3. Show which element is being animated.
        SVGElement target = animElem.TargetElement;
        Console.WriteLine($"Animation target node: {target?.NodeName}");

        // 4. List the languages for which the animation is active.
        Console.WriteLine("systemLanguage values:");
        foreach (string lang in animElem.SystemLanguage)
            Console.WriteLine($"  - {lang}");
    }
}
