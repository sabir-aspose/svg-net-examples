using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // A CSS fragment that contains a known rule (a style rule) and an unknown at‑rule.
        string css = @"
            .box { fill: red; }
            @my‑custom‑rule { something: else; }
        ";

        // Parse the CSS text into a style‑sheet object.
        ICSSStyleSheet styleSheet = CssParser.Parse(css);

        // Iterate over every rule in the sheet.
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            // Known style rule – we could cast to ICSSStyleRule, but we only care about unknown ones here.
            if (rule is ICSSUnknownRule unknown)
            {
                // The rule is an at‑rule that Aspose.SVG does not understand.
                Console.WriteLine("Found unknown at‑rule:");
                // The base ICSSRule interface provides the raw text of the rule.
                Console.WriteLine(unknown.CSSText);
            }
        }
    }
}
