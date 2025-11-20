using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will scale
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Create a preserveAspectRatio object and set it to xMidYMin
        var par = new SVGPreserveAspectRatio
        {
            // Align = xMidYMin
            Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMIN,
            // Keep the whole rectangle visible (meet mode)
            MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET
        };

        // 4. Apply the preserveAspectRatio to the root <svg> element
        doc.RootElement.PreserveAspectRatio = par;

        // 5. Save the result – the rectangle will be centered horizontally
        //    and placed at the top of the viewport while preserving its aspect ratio.
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with preserveAspectRatio = xMidYMin.");
    }
}
