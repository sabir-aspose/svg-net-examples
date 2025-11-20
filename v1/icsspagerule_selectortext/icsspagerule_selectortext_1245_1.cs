using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element with an @page rule.
        // (Any SVG file with CSS is fine – the example focuses on the API usage.)
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // Obtain the first CSS style sheet attached to the document.
            // In a real scenario you would enumerate doc.CssStyleSheets,
            // but here we assume there is exactly one.
            ICSSStyleSheet styleSheet = doc.CssStyleSheets[0];

            // Find the first @page rule in the sheet.
            // The sheet’s CssRules collection implements ICSSRuleList.
            ICSSPageRule pageRule = null;
            foreach (ICSSRule rule in styleSheet.CssRules)
            {
                if (rule is ICSSPageRule p)
                {
                    pageRule = p;
                    break;
                }
            }

            if (pageRule == null)
            {
                Console.WriteLine("No @page rule found.");
                return;
            }

            // ----- Using SelectorText -----
            // 1. Read the current selector.
            Console.WriteLine("Current @page selector: " + pageRule.SelectorText);

            // 2. Change the selector to target the first page only.
            pageRule.SelectorText = ":first";

            // 3. Verify the change.
            Console.WriteLine("Updated @page selector: " + pageRule.SelectorText);

            // (Optional) Save the modified SVG back to disk.
            doc.Save("sample_modified.svg");
        }
    }
}
