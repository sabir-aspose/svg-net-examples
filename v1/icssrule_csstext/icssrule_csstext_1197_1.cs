using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element
        var svgDoc = new SVGDocument("input.svg");

        // Find the first <style> element – it implements ICSSStyleSheet
        var styleElement = svgDoc.GetElementsByTagName("style")[0] as ICSSStyleSheet;
        if (styleElement == null)
        {
            Console.WriteLine("No <style> element found.");
            return;
        }

        // Get the first rule in that style sheet (any rule implements ICSSRule)
        ICSSRule rule = styleElement.CSSRules[0];
        Console.WriteLine("Original rule text:");
        Console.WriteLine(rule.CSSText);

        // Replace the whole rule with new CSS text
        // (here we change a rectangle's fill and stroke)
        rule.CSSText = "rect { fill: blue; stroke: black; stroke-width: 2; }";

        Console.WriteLine("\nModified rule text:");
        Console.WriteLine(rule.CSSText);

        // Save the modified SVG
        svgDoc.Save("output.svg");
    }
}
