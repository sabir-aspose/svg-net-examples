using System.Drawing;               // for PointF
using Aspose.Svg;
using Aspose.Svg.Builder;           // fluent builder extensions

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the <svg> root and add a <polygon> element
        doc.Root.AddSvg(svg =>
        {
            // Add a polygon and set its points attribute
            svg.AddPolygon(poly =>
            {
                // 1️⃣ Using the double[] overload (x1,y1, x2,y2, …)
                poly.Points(0, 0, 150, 0, 150, 100, 0, 100);

                // 2️⃣ Using the PointF[] overload (alternative way)
                // poly.Points(
                //     new PointF(0, 0),
                //     new PointF(150, 0),
                //     new PointF(150, 100),
                //     new PointF(0, 100));

                // Optional styling
                poly.Fill("lightcoral");
                poly.Stroke("black");
                poly.StrokeWidth(2);
            });
        });

        // Save the SVG file
        doc.Save("polygon.svg");
    }
}
