using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> block with an @font-face rule
        var svg = new SvgDocument("input.svg");

        // The document implements IDocumentCSS – cast to access CSS information
        if (svg is IDocumentCSS cssDoc && cssDoc.StyleSheets.Count > 0)
        {
            // Take the first style sheet (most SVGs have only one)
            var sheet = cssDoc.StyleSheets[0];

            // Walk through all CSS rules and look for @font-face rules
            foreach (ICSSRule rule in sheet.Rules)
            {
                if (rule is ICSSFontFaceRule fontFaceRule)
                {
                    // The declaration block of the rule
                    ICSSStyleDeclaration decl = fontFaceRule.Style;

                    // Show the original text
                    Console.WriteLine("Original @font-face: " + decl.CSSText);

                    // ---- modify the rule -------------------------------------------------
                    // Replace the whole declaration block (any valid CSS text is accepted)
                    decl.CSSText = "font-family: 'MyCustomFont'; src: url('myfont.ttf');";
                    // -----------------------------------------------------------------------

                    Console.WriteLine("Modified @font-face: " + decl.CSSText);
                }
            }

            // Save the SVG with the updated @font-face rule
            svg.Save("output.svg");
        }
    }
}
