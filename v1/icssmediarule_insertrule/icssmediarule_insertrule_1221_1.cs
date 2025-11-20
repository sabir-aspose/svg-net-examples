using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <style> element with a @media rule.
        //    (Any SVG file with a @media block will work.)
        SvgDocument doc = new SvgDocument("input.svg");

        // 2. Get the CSS style sheet attached to the document.
        //    The style sheet implements ICSSStyleSheet and holds all CSS rules.
        ICSSStyleSheet styleSheet = doc.StyleSheet;

        // 3. Locate the first @media rule in the sheet.
        ICSSMediaRule mediaRule = null;
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            if (rule is ICSSMediaRule mr)
            {
                mediaRule = mr;
                break;
            }
        }

        if (mediaRule == null)
        {
            Console.WriteLine("No @media rule found in the SVG.");
            return;
        }

        // 4. Insert a new CSS rule into the media block.
        //    The rule will be placed at index 0 (as the first rule inside @media).
        string newCssRule = "rect { fill: red; }";
        long insertedIndex = mediaRule.InsertRule(newCssRule, 0);

        Console.WriteLine($"Inserted rule at index {insertedIndex} inside the @media block.");

        // 5. (Optional) Save the modified SVG.
        doc.Save("output.svg");
    }
}
