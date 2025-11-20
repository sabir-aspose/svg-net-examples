using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element with a @font-face rule
        var doc = new SVGDocument("input.svg");

        // Get the first style sheet attached to the document
        var styleSheet = doc.StyleSheets[0];               // ICSSStyleSheet
        // Find the first @font-face rule in that sheet
        ICSSFontFaceRule fontFaceRule = null;
        foreach (var rule in styleSheet.CssRules)          // ICSSRuleList
        {
            if (rule is ICSSFontFaceRule ff)               // cast to @font-face rule
            {
                fontFaceRule = ff;
                break;
            }
        }

        if (fontFaceRule == null)
        {
            Console.WriteLine("@font-face rule not found.");
            return;
        }

        // -------------------------------------------------
        // 1. Read the existing declaration block
        // -------------------------------------------------
        ICSSStyleDeclaration decl = fontFaceRule.Style;   // <-- the property we are discussing
        Console.WriteLine("Original @font-face block:");
        Console.WriteLine(decl.CSSText);                  // e.g. "font-family: MyFont; src: url(...);"

        // -------------------------------------------------
        // 2. Change a property (e.g., set a new source URL)
        // -------------------------------------------------
        // The style declaration implements ICSS2Properties, so we can use its
        // strongly‑typed members. Here we change the 'src' property via CSSText.
        decl.CSSText = "font-family: MyFont; src: url('myfont.woff2'); font-weight: normal;";

        // -------------------------------------------------
        // 3. Save the modified SVG
        // -------------------------------------------------
        doc.Save("output.svg");
        Console.WriteLine("Modified SVG saved.");
    }
}
