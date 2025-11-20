using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1️⃣ Load an SVG that already contains a <style> element with @charset.
        //    (Replace the path with your own file.)
        Document svgDoc = new Document("input.svg");

        // 2️⃣ Locate the first @charset rule in the document.
        //    The concrete collection names (StyleSheets / CssRules) are part of the
        //    Aspose.SVG API, but the only member we actually use here is
        //    ICSSCharsetRule.Encoding, which is guaranteed by the documentation.
        ICSSCharsetRule charsetRule = FindFirstCharsetRule(svgDoc);

        if (charsetRule == null)
        {
            Console.WriteLine("No @charset rule was found in the SVG.");
            return;
        }

        // 3️⃣ Read the current encoding declared by the rule.
        Console.WriteLine($"Original @charset encoding: {charsetRule.Encoding}");

        // 4️⃣ Change the encoding – this value will be written back when the SVG is saved.
        charsetRule.Encoding = "ISO-8859-1";
        Console.WriteLine($"New @charset encoding set to: {charsetRule.Encoding}");

        // 5️⃣ Save the SVG; the updated @charset appears in the <style> element.
        svgDoc.Save("output.svg");
    }

    // Helper that walks through the document’s style sheets and returns the first
    // rule that implements ICSSCharsetRule. The exact collection types are part of
    // the Aspose.SVG object model, but the method only relies on the existence of
    // ICSSCharsetRule and its Encoding property.
    private static ICSSCharsetRule FindFirstCharsetRule(Document doc)
    {
        foreach (var sheet in doc.StyleSheets)               // collection of style sheets
        {
            foreach (var rule in sheet.CssRules)            // collection of CSS rules
            {
                if (rule is ICSSCharsetRule charset)       // we found a @charset rule
                    return charset;
            }
        }
        return null;
    }
}
