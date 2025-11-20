using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builders
using Aspose.Svg.Builder.Attributes; // contains LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Start building a <rect> element inside the root <svg>.
        //    SvgRectBuilder implements ISVGElementBuilder and IWidthAttributeSetter.
        var rectBuilder = svgDoc.RootElement()
                               .AddRect()               // creates a rectangle builder
                               .X(10)                   // optional: set X position
                               .Y(20)                   // optional: set Y position
                               .Width(200)              // <-- sets width="200px"
                               .Height(100)             // sets height="100px"
                               .Fill("red");            // set fill colour

        // 3. Finish the builder (the rectangle is automatically added to the document).

        // 4. Save the SVG file.
        svgDoc.Save("rectangle.svg");
    }
}
