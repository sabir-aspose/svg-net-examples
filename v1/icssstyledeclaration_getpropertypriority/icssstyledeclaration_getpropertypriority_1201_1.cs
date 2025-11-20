using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (could be any SVG file)
        var doc = new SVGDocument("sample.svg");

        // Get the first style rule from the document’s style sheet
        // (for the demo we assume there is at least one rule)
        ICSSStyleRule styleRule = (ICSSStyleRule)doc.StyleSheets[0].CssRules[0];

        // The declaration block of the rule
        ICSSStyleDeclaration decl = styleRule.Style;

        // Set a property with the “important” priority
        decl.SetProperty("fill", "red", "important");

        // Retrieve the value and its priority
        string fillValue     = decl.GetPropertyValue("fill");          // "red"
        string fillPriority  = decl.GetPropertyPriority("fill");      // "important"

        Console.WriteLine($"fill: {fillValue}  priority: {fillPriority}");
    }
}
