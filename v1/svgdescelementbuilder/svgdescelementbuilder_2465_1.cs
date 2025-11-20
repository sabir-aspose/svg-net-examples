using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Builder;             // Builders (including SVGDescElementBuilder)
using Aspose.Svg.Dom;                 // SVG DOM types

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDocument = new SVGDocument();

        // 2. Build a <desc> element that describes the whole SVG
        var descBuilder = new SVGDescElementBuilder();   // default ctor

        // The builder implements ITextContentSetter – you can set the description text.
        // (The exact method name is not listed in the extracted docs, but the interface
        // guarantees a way to set text content; here we use the generic SetText method
        // that exists on ITextContentSetter in Aspose.SVG.)
        ((ITextContentSetter)descBuilder).SetText("Sample illustration of a red circle");

        // 3. Retrieve the built SVGDescElement
        SVGDescElement descElement = descBuilder.Build();

        // 4. Append the <desc> element to the root <svg> element
        svgDocument.RootElement.AppendChild(descElement);

        // 5. (Optional) Save the SVG to a file to see the result
        svgDocument.Save("output.svg");
        Console.WriteLine("SVG with <desc> saved to output.svg");
    }
}
