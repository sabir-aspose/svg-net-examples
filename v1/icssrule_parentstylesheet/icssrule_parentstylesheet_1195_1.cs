using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an embedded <style> element.
        //    (any SVG file with CSS will work – here we assume "sample.svg" exists)
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // 2. The document implements IDocumentCSS – it gives access to the
            //    collection of style sheets that belong to the document.
            //    (The property name is `StyleSheets` in Aspose.SVG.)
            var cssDoc = (IDocumentCSS)doc;
            ICSSStyleSheet sheet = cssDoc.StyleSheets[0];   // first style sheet

            // 3. Grab the first rule from that sheet (e.g. a normal style rule).
            ICSSRule firstRule = sheet.CSSRules[0];

            // 4. Use ParentStyleSheet to get back to the sheet that owns the rule.
            ICSSStyleSheet ownerSheet = firstRule.ParentStyleSheet;

            // 5. Demonstrate that the returned sheet is the same instance we started with.
            Console.WriteLine("Rule type: " + firstRule.GetType().Name);
            Console.WriteLine("Owner sheet is the same object: " + ReferenceEquals(sheet, ownerSheet));

            // 6. (Optional) Show the selector text if the rule is a style rule.
            if (firstRule is ICSSStyleRule styleRule)
            {
                Console.WriteLine("Selector: " + styleRule.SelectorText);
                Console.WriteLine("Declarations: " + styleRule.Style.CSSText);
            }
        }
    }
}
