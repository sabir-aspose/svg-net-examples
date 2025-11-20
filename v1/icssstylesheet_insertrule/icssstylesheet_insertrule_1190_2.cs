using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file that already contains a <style> element.
        SvgDocument doc = new SvgDocument("input.svg");

        // The document exposes the collection of style sheets (one per <style> element).
        // Here we take the first style sheet.
        ICSSStyleSheet styleSheet = doc.StyleSheets[0];

        // CSS rule we want to add.
        string newRule = "rect { fill: red; stroke: black; stroke-width: 2; }";

        // Insert the rule at the beginning of the sheet (index = 0).
        // The method returns the index where the rule was placed.
        long insertedIndex = styleSheet.InsertRule(newRule, 0);

        Console.WriteLine($"Rule inserted at index {insertedIndex}");

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
