using System.Drawing;               // for Color
using Aspose.Svg;                    // SVGDocument, etc.
using Aspose.Svg.Builder;           // builder extension methods

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Add the root <svg> element and a <polyline> inside it
        doc.RootElement.AddSvg(svg =>
        {
            // Define four points (x1,y1, x2,y2, …)
            double[] points = { 20, 20, 180, 20, 180, 180, 20, 180 };

            // Insert the polyline with fill, stroke and an id
            svg.AddPolyline(
                points: points,
                fill: Color.LightBlue,
                stroke: Color.DarkBlue,
                id: "myPolyline");
        });

        // Save the result
        doc.Save("polyline.svg");
    }
}
