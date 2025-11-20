using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var document = new SvgDocument();

        // Start building the root <svg> element
        var svgBuilder = new SvgDocumentBuilder(document)
            .SetWidth("200")
            .SetHeight("200");

        // Build a rectangle and attach an onfocusin handler
        svgBuilder
            .AddRect()                     // creates a <rect> builder
            .SetX("20")                    // position X
            .SetY("20")                    // position Y
            .SetWidth("160")               // rectangle width
            .SetHeight("160")              // rectangle height
            .SetFill("lightblue")          // visual style
            .OnFocusIn("console.log('Rectangle is about to receive focus');")
            .Build();                      // finishes the <rect> element

        // Save the SVG file
        document.Save("focusin_example.svg");
    }
}
