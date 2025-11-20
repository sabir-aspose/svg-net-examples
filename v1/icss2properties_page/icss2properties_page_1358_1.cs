using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (or load an existing one)
        var doc = new SVGDocument();

        // 2. Create a @page rule – the API for creating a rule is
        //    document.CreateCSSPageRule (the exact name may differ, but the
        //    returned object implements ICSSPageRule).
        ICSSPageRule pageRule = doc.CreateCSSPageRule("@page");

        // 3. The Style property of the rule is a CSS declaration block.
        //    It implements ICSS2Properties, so we can cast it.
        ICSS2Properties pageStyle = pageRule.Style as ICSS2Properties;

        // 4. Set the CSS2 “page” property.
        pageStyle.Page = "my-custom-page";

        // 5. (Optional) Verify the value.
        Console.WriteLine($"Page property value: {pageStyle.Page}");

        // 6. Add the rule to the document’s style sheet collection.
        doc.StyleSheets.Add(pageRule);

        // 7. Save the SVG – the @page rule will be written to the <style> element.
        doc.Save("output.svg");
    }
}
