using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SvgDocument();

        // -------------------------------------------------
        // Define a base pattern that will be reused
        // -------------------------------------------------
        var basePattern = new SVGPatternElementBuilder()
            .Href(null)                     // no reference – this is the original pattern
            .AddStyle("width", "20")        // example style – any other builder calls can be chained
            .AddStyle("height", "20")
            .AddStyle("patternUnits", "userSpaceOnUse");

        // Add the base pattern to the document (the builder creates the element)
        doc.RootElement.AppendChild(basePattern.Build());

        // Give the base pattern an id so it can be referenced
        var basePatternElement = (Aspose.Svg.SVGPatternElement)doc.GetElementById("basePattern");
        if (basePatternElement == null)
        {
            // If the element has no id yet, set it manually
            basePatternElement = (Aspose.Svg.SVGPatternElement)doc.RootElement.LastChild;
            basePatternElement.Id = "basePattern";
        }

        // -------------------------------------------------
        // Define a second pattern that inherits from the base pattern
        // -------------------------------------------------
        var derivedPattern = new SVGPatternElementBuilder()
            .Href("#basePattern")           // <-- reference to the base pattern
            .AddStyle("x", "10")            // you can still override/extend attributes
            .AddStyle("y", "10");

        // Add the derived pattern to the document
        doc.RootElement.AppendChild(derivedPattern.Build());

        // -------------------------------------------------
        // Save the SVG (optional – just to see the result)
        // -------------------------------------------------
        doc.Save("pattern-inheritance.svg");
        Console.WriteLine("SVG file created.");
    }
}
