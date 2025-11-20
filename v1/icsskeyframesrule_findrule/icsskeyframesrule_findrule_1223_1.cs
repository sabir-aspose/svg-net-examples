using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class FindKeyframeDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Get the style sheet (creates one if missing)
        var styleSheet = svgDoc.StyleSheets[0];

        // 3. Append a new @keyframes rule named "slide"
        var keyframes = (ICSSKeyframesRule)styleSheet.InsertRule("@keyframes slide {}", 0);

        // 4. Add two key‑frame rules: 0% and 100%
        keyframes.AppendRule("0% { transform: translateX(0); }");
        keyframes.AppendRule("100% { transform: translateX(200px); }");

        // 5. Find the rule for the 100% key
        ICSSKeyframeRule endRule = keyframes.FindRule("100%");

        if (endRule != null)
        {
            // 6. Output the selector text and the style declaration
            Console.WriteLine($"Found keyframe: {endRule.KeyText}");
            Console.WriteLine($"Style: {endRule.Style.CssText}");
        }
        else
        {
            Console.WriteLine("Keyframe not found.");
        }
    }
}
