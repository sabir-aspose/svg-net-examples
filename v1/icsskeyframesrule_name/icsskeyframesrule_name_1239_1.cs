using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> with a @keyframes rule.
        //    (Replace the path with your own SVG file.)
        var doc = new SVGDocument("animation.svg");

        // 2. Get the first <style> element (CSSStyleSheet) from the document.
        var styleElement = (CSSStyleSheet)doc.GetElementsByTagName("style")[0];
        var cssRules = styleElement.CssRules;   // ICSSRuleList

        // 3. Find the first @keyframes rule (ICSSKeyframesRule).
        ICSSKeyframesRule keyframesRule = null;
        foreach (ICSSRule rule in cssRules)
        {
            if (rule is ICSSKeyframesRule kf)
            {
                keyframesRule = kf;
                break;
            }
        }

        if (keyframesRule == null)
        {
            Console.WriteLine("No @keyframes rule found.");
            return;
        }

        // 4. Use the Name property – this is the value you would set in animation-name.
        Console.WriteLine($"Keyframes name: {keyframesRule.Name}");

        // 5. (Optional) List the individual keyframe selectors contained in the rule.
        foreach (ICSSKeyframeRule kfRule in keyframesRule.CSSRules)
        {
            Console.WriteLine($"  key: {kfRule.KeyText}  →  style: {kfRule.Style.CssText}");
        }
    }
}
