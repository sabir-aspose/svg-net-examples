using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SvgDocument();

        // Add a <polyline> element – the returned builder implements IPointsAttributeSetter
        IPointsAttributeSetter polyline = doc.RootElement
                                            .AddChild("polyline")   // creates a generic element builder
                                            as IPointsAttributeSetter;

        // Set the "points" attribute (x1,y1 x2,y2 …)
        polyline?.Attribute("points", "0,0 150,0 150,150 0,150");

        // Optionally set a stroke so the shape is visible
        polyline?.Attribute("stroke", "black");
        polyline?.Attribute("fill", "none");

        // Save the SVG file
        doc.Save("polyline.svg");
    }
}
