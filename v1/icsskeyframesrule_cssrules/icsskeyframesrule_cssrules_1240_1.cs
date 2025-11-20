using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (or create a new one)
        var doc = new SVGDocument();

        // Create a new @keyframes rule named "slide"
        var keyframesRule = doc.CreateKeyframesRule("slide");

        // Append two keyframes: 0% (from) and 100% (to)
        keyframesRule.AppendRule("0% { transform: translateX(0); }");
        keyframesRule.AppendRule("100% { transform: translateX(200px); }");

        // Access the list of keyframe rules via CSSRules
        ICSSRuleList keyframeList = keyframesRule.CSSRules;

        // Enumerate and print each keyframe's selector (KeyText) and a style property
        foreach (ICSSKeyframeRule kf in keyframeList)
        {
            Console.WriteLine($"Key: {kf.KeyText}");
            // The Style property is an ICSSStyleDeclaration; get a specific property value
            string transform = kf.Style.GetPropertyValue("transform");
            Console.WriteLine($"  transform = {transform}");
        }

        // Find a specific keyframe (e.g., "100%")
        var endKeyframe = keyframesRule.FindRule("100%");
        if (endKeyframe != null)
        {
            // Modify its style
            endKeyframe.Style.SetProperty("transform", "translateX(300px)");
        }

        // Delete the 0% keyframe
        keyframesRule.DeleteRule("0%");

        // Add the @keyframes rule to the document's style sheet
        doc.StyleSheets[0].InsertRule(keyframesRule, 0);

        // (Optional) Save the SVG to see the result
        doc.Save("output.svg");
    }
}
