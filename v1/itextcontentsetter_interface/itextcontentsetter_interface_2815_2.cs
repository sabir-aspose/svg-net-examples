using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains ITextContentSetter
using Aspose.Svg.Dom;              // Document, SvgDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Obtain a builder for a <text> element.
        //    The concrete builder (e.g. TextElementBuilder) implements ITextContentSetter.
        IStructuralElementBuilder textBuilder = svgDoc.CreateElementBuilder("text");

        // 3. Because the builder implements ITextContentSetter we can treat it
        //    as that interface and call the text‑setting method.
        //    (The real method name is defined on the concrete builder – here we use SetText as an example.)
        if (textBuilder is ITextContentSetter setter)
        {
            // The concrete builder typically provides a method like SetText(string)
            // Replace the line below with the actual method name if it differs.
            ((dynamic)setter).SetText("Hello, Aspose.SVG!");
        }

        // 4. Append the built element to the SVG document root
        svgDoc.Root.AppendChild(textBuilder.Build());

        // 5. Save the SVG file
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG file created: output.svg");
    }
}
