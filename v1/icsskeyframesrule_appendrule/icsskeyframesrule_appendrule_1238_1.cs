using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class AppendKeyframeDemo
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <style> with an @keyframes rule.
        var doc = new SVGDocument("input.svg");

        // 2. Get the first style sheet (the <style> element is exposed as a CSSStyleSheet).
        CSSStyleSheet styleSheet = (CSSStyleSheet)doc.StyleSheets[0];

        // 3. Find the @keyframes rule we want to extend.
        ICSSKeyframesRule keyframes = null;
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            if (rule is ICSSKeyframesRule kf && kf.Name == "fade")
            {
                keyframes = kf;
                break;
            }
        }

        if (keyframes == null)
        {
            Console.WriteLine("No @keyframes named 'fade' found.");
            return;
        }

        // 4. Append a new key‑frame (at 50% of the animation duration).
        //    The syntax is exactly the same as inside an @keyframes block.
        keyframes.AppendRule("50% { opacity: 0.5; }");

        // 5. (Optional) Verify that the rule was added.
        ICSSKeyframeRule added = keyframes.FindRule("0.5");   // 0.5 == 50%
        Console.WriteLine($"Added rule: {added?.KeyText}");

        // 6. Save the modified SVG.
        doc.Save("output.svg");
    }
}
