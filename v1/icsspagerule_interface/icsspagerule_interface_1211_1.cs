using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a style sheet that contains a @page rule.
        //    (In a real scenario you would load an existing style sheet from a file or SVG.)
        var css = "@page { size: A4; margin: 1cm; }";
        var styleSheet = new CSSStyleSheet();          // implements ICSSStyleSheet
        styleSheet.CSSText = css;                      // whole sheet as text

        // 2. The first rule in the sheet is the @page rule.
        var pageRule = styleSheet.CSSRules[0] as ICSSPageRule;
        if (pageRule == null) return;

        // 3. Read the selector (normally empty for the default page rule).
        Console.WriteLine($"Original selector: \"{pageRule.SelectorText}\"");

        // 4. Change the selector – e.g. target a named page.
        pageRule.SelectorText = ":first";
        Console.WriteLine($"New selector: \"{pageRule.SelectorText}\"");

        // 5. Access the declaration block and inspect one of its properties.
        //    The Style object implements ICSSStyleDeclaration.
        var styleDecl = pageRule.Style;
        Console.WriteLine($"Original CSS text of the rule: {pageRule.CSSText}");

        // 6. (Optional) modify a property – the declaration block exposes
        //    the usual CSSStyleDeclaration members (setProperty, getPropertyValue, …).
        //    Here we just demonstrate reading the existing “margin” value.
        string margin = styleDecl.GetPropertyValue("margin");
        Console.WriteLine($"Current margin: {margin}");
    }
}
