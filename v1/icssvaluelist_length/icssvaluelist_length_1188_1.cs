using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var document = new SVGDocument("sample.svg");

        // Get the first style sheet attached to the SVG (if any)
        ICSSStyleSheet styleSheet = document.StyleSheets[0];

        // Get the first CSS rule (e.g. a selector with a property)
        ICSSRule rule = styleSheet.CssRules[0];

        // Assume the rule is a style rule and has a property "margin"
        var styleRule = rule as ICSSStyleRule;
        if (styleRule == null) return;

        // Retrieve the value list for the "margin" property
        ICSSValueList marginValues = styleRule.Style.GetPropertyValue("margin") as ICSSValueList;
        if (marginValues == null) return;

        // **Use Length to know how many values are present**
        Console.WriteLine($"Number of values in the 'margin' list: {marginValues.Length}");

        // Iterate over the values (optional)
        for (int i = 0; i < marginValues.Length; i++)
        {
            Console.WriteLine($"  value[{i}] = {marginValues.Item(i).CssText}");
        }
    }
}
