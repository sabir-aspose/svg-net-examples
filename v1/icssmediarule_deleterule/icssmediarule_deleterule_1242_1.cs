using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> element with a @media rule.
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <style> element and obtain its CSSStyleSheet.
        var styleElement = (SVGStyleElement)doc.GetElementsByTagName("style")[0];
        var styleSheet = (ICSSStyleSheet)styleElement.StyleSheet;

        // 3. Locate the first @media rule inside the stylesheet.
        ICSSMediaRule mediaRule = null;
        for (int i = 0; i < styleSheet.CSSRules.Length; i++)
        {
            var rule = styleSheet.CSSRules[i];
            if (rule is ICSSMediaRule mr)
            {
                mediaRule = mr;
                break;
            }
        }

        if (mediaRule == null)
        {
            Console.WriteLine("No @media rule found.");
            return;
        }

        // 4. Show how many inner rules the media block currently has.
        Console.WriteLine($"Media block contains {mediaRule.CSSRules.Length} rule(s).");

        // 5. Delete the first inner rule (index = 0).
        mediaRule.DeleteRule(0);

        // 6. Verify the deletion.
        Console.WriteLine($"After deletion, media block contains {mediaRule.CSSRules.Length} rule(s).");

        // 7. Save the modified SVG.
        doc.Save("output.svg");
    }
}
