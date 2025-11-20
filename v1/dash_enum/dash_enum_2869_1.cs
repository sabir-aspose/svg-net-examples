using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a simple line element
        var line = new SvgLine()
        {
            X1 = 10,
            Y1 = 20,
            X2 = 200,
            Y2 = 20,
            Stroke = "black",
            StrokeWidth = 2
        };

        // Apply a dash pattern – here we use the solid style (Dash.None)
        // The builder’s StrokeDashArray property expects a Dash enum value.
        line.StrokeDashArray = Dash.None;   // solid line

        // Add the line to the document and save
        doc.Root.AppendChild(line);
        doc.Save("solid-line.svg");
    }
}
