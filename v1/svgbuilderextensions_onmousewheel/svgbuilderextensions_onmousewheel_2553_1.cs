using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder types and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a simple <rect> element and attach an onmousewheel handler.
        //    SvgRectBuilder implements ISVGElementBuilder and IGlobalEventAttributeSetter,
        //    therefore the extension method can be used.
        var rectBuilder = new SvgRectBuilder()
            .WithX(10)                     // set X position
            .WithY(10)                     // set Y position
            .WithWidth(200)                // set width
            .WithHeight(100)               // set height
            .WithFill("lightblue")         // visual style
            .OnMouseWheel("handleWheel(evt)"); // <-- attach the event

        // 3. Add the built rectangle to the document.
        doc.Root.AppendChild(rectBuilder.Build());

        // 4. Save the SVG file.
        doc.Save("mousewheel_example.svg");
    }
}
