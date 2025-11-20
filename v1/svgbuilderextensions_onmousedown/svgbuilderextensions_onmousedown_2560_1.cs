using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder types and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a simple <rect> element.
        //    (The concrete builder type is not important for the example – any
        //     ISVGElementBuilder that also implements IGlobalEventAttributeSetter works.)
        var rectBuilder = new SvgRectElementBuilder()
                              .SetX(20)                     // position X
                              .SetY(30)                     // position Y
                              .SetWidth(150)                // width
                              .SetHeight(80)                // height
                              // 3. Attach a mouse‑down handler.
                              .OnMouseDown("alert('Rectangle clicked!');");

        // 4. Build the element and add it to the document.
        svgDoc.RootNode.AppendChild(rectBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("MouseDownExample.svg");
    }
}
