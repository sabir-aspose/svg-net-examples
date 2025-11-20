using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a style rule.
        // <svg><style>.myRect{ fill:#ff0000; stroke-width:4px; }</style>
        //      <rect class="myRect" x="10" y="10" width="100" height="50"/>
        // </svg>
        var svgDoc = new SVGDocument(
            @"<svg xmlns='http://www.w3.org/2000/svg'>
                <style>.myRect{ fill:#ff0000; stroke-width:4px; }</style>
                <rect class='myRect' x='10' y='10' width='100' height='50'/>
              </svg>");

        // Get the first (and only) style rule from the embedded stylesheet.
        var styleSheet = (ICSSStyleSheet)svgDoc.StyleSheets[0];
        var styleRule   = (ICSSStyleRule)styleSheet.CssRules[0];

        // The declaration block of the rule.
        ICSSStyleDeclaration decl = styleRule.Style;

        // 1️⃣ Retrieve the CSSValue for a longhand property (stroke-width).
        CSSValue strokeWidthValue = decl.GetPropertyCSSValue("stroke-width");
        Console.WriteLine($"stroke-width CSSValue type: {strokeWidthValue?.GetType().Name}");

        // 2️⃣ Retrieve the same value as a string (for comparison).
        string strokeWidthStr = decl.GetPropertyValue("stroke-width");
        Console.WriteLine($"stroke-width string value: {strokeWidthStr}");

        // 3️⃣ Try a shorthand property – this returns null.
        CSSValue marginValue = decl.GetPropertyCSSValue("margin");
        Console.WriteLine($"margin CSSValue is null? {marginValue == null}");

        // 4️⃣ Get the priority (e.g., “important”) – empty string if not set.
        string fillPriority = decl.GetPropertyPriority("fill");
        Console.WriteLine($"fill priority: '{fillPriority}'");
    }
}
