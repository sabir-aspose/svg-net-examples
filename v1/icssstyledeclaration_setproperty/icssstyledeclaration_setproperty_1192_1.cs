using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Get the first style rule from the first style sheet
        // (for simplicity we assume the document already contains a <style> element)
        IDocumentCSS cssDoc = (IDocumentCSS)doc;
        ICSSStyleSheet sheet = cssDoc.StyleSheets[0];
        ICSSStyleRule rule = (ICSSStyleRule)sheet.CssRules[0];

        // The declaration block we will modify
        ICSSStyleDeclaration style = rule.Style;

        // 1️⃣ Set a property with the default priority
        style.SetProperty("stroke", "red");               // stroke: red;

        // 2️⃣ Set a property and mark it as !important
        style.SetProperty("stroke-width", "4", "important"); // stroke-width: 4 !important;

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
