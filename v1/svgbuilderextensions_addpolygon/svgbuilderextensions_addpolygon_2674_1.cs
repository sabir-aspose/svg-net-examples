using System.Drawing;               // for Color
using Aspose.Svg;                    // SVGDocument
using Aspose.Svg.Builder;            // extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get the root builder (the <svg> element).
        var svgBuilder = doc.RootElementBuilder;

        // 3. Add a polygon (a simple triangle) with fill and stroke.
        svgBuilder.AddPolygon(
            points: new double[] { 10, 10, 200, 10, 110, 150 }, // x0,y0, x1,y1, x2,y2
            fill:   Color.LightBlue,      // fill colour
            stroke: Color.DarkBlue,       // stroke colour
            id:     "myTriangle");        // optional id

        // 4. Save the SVG file.
        doc.Save("triangle.svg");
    }
}
