using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Builder;        // builder extensions and enums

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element.
        //    The builder returned by AddRect implements IAttributeSetter &
        //    IPresentationAttributeSetter, so the Cursor extension is available.
        var rectBuilder = svgDoc.RootElement()
                               .AddRect(20, 20, 150, 80);   // x, y, width, height

        // 3. Set the cursor that should appear when the mouse hovers over the rectangle.
        rectBuilder.Cursor(Cursor.Pointer);   // ← the API we are demonstrating

        // 4. (Optional) Add another element with a different cursor.
        var circleBuilder = svgDoc.RootElement()
                                 .AddCircle(200, 60, 40);   // cx, cy, r
        circleBuilder.Cursor(Cursor.Crosshair);

        // 5. Save the SVG file.
        svgDoc.Save("cursor-demo.svg");
    }
}
