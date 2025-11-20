using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the Visibility enum

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a rectangle (width=100, height=50) at (10,10)
        var rectBuilder = new RectangleBuilder()
            .SetX(10)
            .SetY(10)
            .SetWidth(100)
            .SetHeight(50)
            // Set the visibility – here we hide the rectangle but keep it in layout
            .SetVisibility(Visibility.Hidden);

        // Add the rectangle to the document
        doc.RootElement.AppendChild(rectBuilder.Build());

        // Save the SVG to a file (or stream)
        doc.Save("visibility_example.svg");

        Console.WriteLine("SVG created – rectangle visibility set to Hidden.");
    }
}
