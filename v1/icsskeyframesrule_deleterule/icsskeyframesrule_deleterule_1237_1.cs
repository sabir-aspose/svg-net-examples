using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a @keyframes rule
        var doc = new SVGDocument("animation.svg");

        // 2. Get the first <style> element (its sheet holds the CSS rules)
        var styleElement = (SVGStyleElement)doc.GetElementsByTagName("style")[0];
        var styleSheet = styleElement.Sheet;

        // 3. Find the @keyframes rule we want to edit (e.g. name = "slide")
        ICSSKeyframesRule keyframesRule = null;
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSKeyframesRule kf && kf.Name == "slide")
            {
                keyframesRule = kf;
                break;
            }
        }

        if (keyframesRule == null)
        {
            Console.WriteLine("Keyframes rule 'slide' not found.");
            return;
        }

        // 4. Show existing keyframe keys (optional)
        Console.WriteLine("Before delete:");
        foreach (ICSSKeyframeRule kf in keyframesRule.CSSRules)
            Console.WriteLine($"  {kf.KeyText}");

        // 5. Delete the keyframe at 50% (or "0.5")
        keyframesRule.DeleteRule("50%");   // does nothing if 50% is absent

        // 6. Verify the deletion
        Console.WriteLine("\nAfter delete:");
        foreach (ICSSKeyframeRule kf in keyframesRule.CSSRules)
            Console.WriteLine($"  {kf.KeyText}");

        // 7. Save the modified SVG (optional)
        doc.Save("animation_modified.svg");
    }
}
