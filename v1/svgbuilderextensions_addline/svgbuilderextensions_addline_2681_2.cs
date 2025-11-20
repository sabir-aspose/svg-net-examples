using System.Drawing;               // for Color
using Aspose.Svg;                   // SVGDocument
using Aspose.Svg.Builder;           // builder extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svg = new SVGDocument();

        // 2. Add a <line> element to the root element.
        svg.Root.AddLine(
            x1: 30,                     // start X
            y1: 40,                     // start Y
            x2: 250,                    // end X
            y2: 180,                    // end Y
            fill: null,                 // no fill for a line
            stroke: Color.DarkRed,      // line colour
            id: "myLine",               // optional id
            extend: lineBuilder =>      // optional extra configuration
            {
                // Set the stroke width (any other attribute can be set here).
                lineBuilder.SetAttribute("stroke-width", "3");
            });

        // 3. Save the SVG to a file.
        svg.Save("LineExample.svg");
    }
}
