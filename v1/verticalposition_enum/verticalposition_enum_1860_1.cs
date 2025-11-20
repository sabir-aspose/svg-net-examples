using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the VerticalPosition enum

class Program
{
    static void Main()
    {
        // Choose a vertical position – you could get this from UI, config, etc.
        VerticalPosition vPos = VerticalPosition.Center;

        // Example: map the enum to a Y‑coordinate (0‑100 for simplicity)
        int y = vPos switch
        {
            VerticalPosition.Top    => 0,   // top edge
            VerticalPosition.Center => 50,  // middle of the canvas
            VerticalPosition.Bottom => 100, // bottom edge
            _ => throw new ArgumentOutOfRangeException()
        };

        // Build a very small SVG document
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");          // left offset
        rect.SetAttribute("y", y.ToString()); // vertical offset from enum
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "20");
        rect.SetAttribute("fill", "steelblue");

        doc.RootElement.AppendChild(rect);

        // Save the SVG (in a real app you would write to a file or stream)
        string svgXml = doc.SaveToString();
        Console.WriteLine(svgXml);
    }
}
