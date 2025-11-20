using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a <rect> element and attach an onmouseout handler.
        //    The concrete builder type (e.g., SvgRectBuilder) implements
        //    ISVGElementBuilder and IGlobalEventAttributeSetter, so the
        //    extension method is available.
        var rectBuilder = new SvgRectBuilder()
            .WithX(10)                // position X
            .WithY(20)                // position Y
            .WithWidth(150)           // width
            .WithHeight(100)          // height
            .WithFill("orange")       // fill colour
            .OnMouseOut("handleMouseOut(evt)"); // <-- the extension we are describing

        // 3. Add the built rectangle to the document.
        doc.RootElement().AppendChild(rectBuilder.Build());

        // 4. Save the SVG file.
        doc.Save("rectangle-with-mouseout.svg");
    }
}
