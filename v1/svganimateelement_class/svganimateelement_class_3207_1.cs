using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that already has an <animate> element
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <animate> element (it derives from SVGAnimateElement)
        SVGAnimateElement animate = (SVGAnimateElement)doc.GetElementsByTagName("animate")[0];

        // 3. Show which element is being animated
        SVGElement target = animate.TargetElement;
        Console.WriteLine($"Animating element: <{target.NodeName}> (id='{target.GetAttribute("id")}')");

        // 4. Change the animation duration from the original value to 5 seconds
        //    The Attributes collection is a NamedNodeMap – we can set the value directly.
        animate.Attributes["dur"].Value = "5s";

        // 5. (Optional) Verify that the change took effect
        Console.WriteLine($"New duration: {animate.Attributes["dur"].Value}");

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
