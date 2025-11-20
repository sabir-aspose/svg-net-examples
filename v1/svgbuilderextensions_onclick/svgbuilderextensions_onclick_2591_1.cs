using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder types and extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle and attach a click handler.
        //    SvgRectBuilder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore the OnClick extension is available.
        var rectBuilder = new SvgRectBuilder()
                              .WithX(10)                // position X
                              .WithY(20)                // position Y
                              .WithWidth(200)
                              .WithHeight(100)
                              .WithFill("lightblue")
                              .OnClick("alert('Rectangle clicked!')"); // <-- our call

        // 3. Add the built rectangle to the document’s root <svg> element.
        svgDoc.RootElement().AppendChild(rectBuilder.Build());

        // 4. Save the SVG file.
        svgDoc.Save("rectangle_with_click.svg");
    }
}
