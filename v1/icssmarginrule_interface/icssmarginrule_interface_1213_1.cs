using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that has a @margin rule.
        // Example SVG content (inline for brevity):
        // <svg xmlns="http://www.w3.org/2000/svg">
        //   <style type="text/css">
        //     @margin my-margin {
        //       margin-top: 10px;
        //       margin-bottom: 5px;
        //     }
        //   </style>
        // </svg>
        using var document = new SVGDocument("sample.svg");

        // 2. Get the first style sheet (the <style> element creates one).
        ICSSStyleSheet styleSheet = document.StyleSheets[0];

        // 3. Iterate over all rules and look for a margin rule.
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSMarginRule marginRule)
            {
                Console.WriteLine($"Found @margin rule: name = '{marginRule.Name}'");

                // The declaration block inside the rule.
                ICSSStyleDeclaration decl = marginRule.Style;

                // Show the current CSS text (without the surrounding braces).
                Console.WriteLine("Current declarations: " + decl.CSSText);

                // 4. Modify the rule – add a left margin.
                decl.CSSText += "; margin-left: 15px";

                // Verify the change.
                Console.WriteLine("Updated declarations: " + decl.CSSText);
            }
        }

        // (Optional) Save the modified SVG.
        document.Save("sample_modified.svg");
    }
}
