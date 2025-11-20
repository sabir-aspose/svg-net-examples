using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <style> with an @media block.
        //    (The SVG string is kept tiny for the demo.)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
            <style type='text/css'>
                @media (max-width: 600px) {
                    .red { fill: red; }
                }
                .blue { fill: blue; }
            </style>
            <rect class='red'  x='10' y='10' width='80' height='80'/>
            <rect class='blue' x='110' y='10' width='80' height='80'/>
        </svg>";

        // Parse the SVG document.
        var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 2. Get the CSS style sheet that belongs to the document.
        IDocumentCSS docCss = (IDocumentCSS)document;
        ICSSStyleSheet styleSheet = docCss.StyleSheets[0];   // first (and only) sheet

        // 3. Walk through the top‑level rules.
        ICSSRuleList ruleList = styleSheet.CssRules;
        for (int i = 0; i < ruleList.Length; i++)
        {
            ICSSRule rule = ruleList.Item(i);

            // The rule can be a style rule or an at‑rule (e.g. @media).
            // If it is a media rule, its nested rules are in its CssRules collection.
            if (rule.Type == (short)CSSRuleType.MEDIA_RULE)   // MEDIA_RULE = 4 in the spec
            {
                // Cast to the media‑rule interface.
                var mediaRule = (ICSSMediaRule)rule;

                // 4. Examine each rule inside the @media block.
                foreach (ICSSRule inner in mediaRule.CssRules)
                {
                    Console.WriteLine($"Inner rule: {inner.CSSText}");
                    // ParentRule points back to the @media rule.
                    Console.WriteLine($"Parent rule type: {inner.ParentRule?.Type}");
                }
            }
            else
            {
                // Top‑level rule (e.g. the .blue selector)
                Console.WriteLine($"Top‑level rule: {rule.CSSText}");
                Console.WriteLine($"Parent rule: {(rule.ParentRule == null ? "null" : "unexpected")}"); 
            }
        }
    }
}
