using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Use the extension method that internally creates an SVGPolylineElementBuilder.
        //    (AddPolyline is part of SVGBuilderExtensions and returns the same builder
        //    so you can chain other attribute setters if needed.)
        doc.RootElement
           .AddPolyline(
               points: "0,0 150,0 150,150 0,150",   // four corners of a square
               stroke: "steelblue",
               fill:   "none",
               strokeWidth: 2);

        // 3. Save the result.
        doc.Save("polyline.svg");
    }
}
