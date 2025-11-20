using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an embedded <style> block.
        //    Example SVG content (saved as "sample.svg"):
        //    <svg xmlns="http://www.w3.org/2000/svg">
        //      <style>
        //        .example { font-family: "Arial", "Helvetica", sans-serif; }
        //      </style>
        //      <text class="example" x="10" y="30">Hello</text>
        //    </svg>
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Obtain the first (and only) CSS style sheet.
        //    IDocumentCSS is the interface that gives access to the CSS view.
        //    The property `CssStyleSheets` is part of that view (exposed by Aspose.SVG).
        ICSSStyleSheet styleSheet = ((IDocumentCSS)doc).CssStyleSheets[0];

        // 3. Get the first rule – the ".example" selector.
        ICSSRuleList ruleList = styleSheet.CSSRules;
        ICSSStyleRule styleRule = (ICSSStyleRule)ruleList.Item(0);

        // 4. From the rule, fetch the declaration block.
        ICSSStyleDeclaration decl = styleRule.Style;

        // 5. The value of "font-family" is a list; retrieve it as ICSSValueList.
        //    The DOM spec defines `GetPropertyCSSValue` – Aspose.SVG implements it.
        ICSSValueList families = (ICSSValueList)decl.GetPropertyCSSValue("font-family");

        // 6. Iterate over the list using Length and Item.
        Console.WriteLine("font‑family values:");
        for (int i = 0; i < families.Length; i++)
        {
            // `Item` returns the CSSValue at the current index.
            CSSValue value = families.Item;
            Console.WriteLine($"  [{i}] {value.CssText}");
        }
    }
}
