using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> element with a @media block
        var doc = new SVGDocument("media-example.svg");

        // 2. Get the CSS style sheet attached to the document
        IDocumentCSS docCss = (IDocumentCSS)doc;
        ICSSStyleSheet styleSheet = docCss.StyleSheets[0];   // first style sheet

        // 3. Find the first @media rule in the sheet
        ICSSMediaRule mediaRule = null;
        for (long i = 0; i < styleSheet.CSSRules.Length; i++)
        {
            var rule = styleSheet.CSSRules[i];
            if (rule is ICSSMediaRule m)
            {
                mediaRule = m;
                break;
            }
        }

        if (mediaRule == null)
        {
            Console.WriteLine("No @media rule found.");
            return;
        }

        // 4. Enumerate the rules that belong to the @media block
        Console.WriteLine("@media " + mediaRule.Media.MediaText + " contains:");
        ICSSRuleList innerRules = mediaRule.CSSRules;   // <-- the property we are demonstrating

        for (long i = 0; i < innerRules.Length; i++)
        {
            var inner = innerRules[i];
            Console.WriteLine($"  [{i}] {inner.CSSText}");
        }

        // 5. (optional) Insert a new rule into the @media block
        mediaRule.InsertRule("p { color: red; }", innerRules.Length);

        // 6. Verify the insertion
        Console.WriteLine("\nAfter insertion:");
        for (long i = 0; i < innerRules.Length; i++)
            Console.WriteLine($"  [{i}] {innerRules[i].CSSText}");
    }
}
