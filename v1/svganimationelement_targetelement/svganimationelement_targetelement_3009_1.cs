using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains SVGDocument, SVGElement, etc.
using Aspose.Svg.Dom.Svg;      // contains SVGAnimationElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains an <animate> element.
        //    (Assume the file “sample.svg” has <rect id="box"> … <animate …/> )
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Find the first animation element in the document.
        //    The DOM API provides GetElementsByTagName – we cast the result to SVGAnimationElement.
        SVGAnimationElement anim = (SVGAnimationElement)
            doc.GetElementsByTagName("animate")[0];

        // 3. Obtain the element that is being animated.
        SVGElement target = anim.TargetElement;

        // 4. Use the target element – e.g., print its tag name and id.
        Console.WriteLine($"Animated element tag: {target.TagName}");
        Console.WriteLine($"Animated element id : {target.GetAttribute("id")}");
    }
}
