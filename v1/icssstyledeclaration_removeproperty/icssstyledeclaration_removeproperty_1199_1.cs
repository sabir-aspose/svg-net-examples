using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("input.svg");

        // Get the first CSS style rule (for demo purposes)
        // The document’s style sheet is accessed through IDocumentCSS
        var styleSheet = ((IDocumentCSS)doc).StyleSheets[0];
        var styleRule = (ICSSStyleRule)styleSheet.CssRules[0];

        // The declaration block of the rule
        ICSSStyleDeclaration style = styleRule.Style;

        // Show the original value of the property we will remove
        Console.WriteLine("Before: fill = " + style.GetPropertyValue("fill"));

        // Remove the 'fill' property from this rule
        string removedValue = style.RemoveProperty("fill");
        Console.WriteLine("Removed value: " + removedValue);

        // Verify that the property is gone
        Console.WriteLine("After: fill = " + style.GetPropertyValue("fill"));

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
