using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // The root element (the <svg> tag) implements IDescriptiveElementBuilder,
        // so we can add a <desc> element to it.
        svgDoc.Root
            .AddDesc(desc =>                     // configure the <desc> element
            {
                // Add the textual description.
                // SVGDescElementBuilder implements ITextContentSetter,
                // so we can reuse the AddContent extension method.
                desc.AddContent("A simple blue rectangle created with Aspose.SVG.");
            })
            // (Optional) add a rectangle just to have visible content
            .AddRect(rect => rect
                .SetX(10)
                .SetY(10)
                .SetWidth(120)
                .SetHeight(80)
                .SetFill("steelblue"));

        // Save the SVG file
        svgDoc.Save("output.svg");
    }
}
