using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Dom.Css;             // CSS interfaces

class Program
{
    static void Main()
    {
        // Load an existing SVG file (replace with your own path)
        var svgDoc = new SvgDocument("input.svg");

        // ---------------------------------------------------------
        // 1️⃣ Get the first CSS rule from the first style sheet.
        //    (All SVG documents expose their style sheets through
        //     the IDocumentCSS interface – the concrete type is
        //     SvgDocument, which implements it.)
        // ---------------------------------------------------------
        var styleSheet = svgDoc.StyleSheets[0];                 // ICSSStyleSheet
        var cssRule    = (ICSSStyleRule)styleSheet.CssRules[0]; // first rule
        var decl       = cssRule.Style;                         // ICSSStyleDeclaration

        // ---------------------------------------------------------
        // 2️⃣ Change the outline‑style of that rule.
        // ---------------------------------------------------------
        decl.OutlineStyle = "dotted";   // any valid CSS outline‑style value

        // ---------------------------------------------------------
        // 3️⃣ Save the modified SVG.
        // ---------------------------------------------------------
        svgDoc.Save("output.svg");
    }
}
