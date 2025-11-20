using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace
using Aspose.Svg;                  // Core SVG classes (optional for this demo)

class Program
{
    static void Main()
    {
        // Create a semi‑transparent teal colour:
        //   cyan = 0.8, magenta = 0.0, yellow = 0.2, key = 0.0, alpha = 0.5
        Color teal = Color.FromCmyka(0.8f, 0.0f, 0.2f, 0.0f, 0.5f);

        // Show the RGBA representation
        Console.WriteLine("Created color: " + teal.ToString());

        // (Optional) Use the colour in an SVG document
        var doc = new Aspose.Svg.SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", teal.ToString());   // apply the colour
        doc.RootElement.AppendChild(rect);

        // Save the SVG (demonstrates that the colour is applied)
        doc.Save("cmyka_example.svg");
        Console.WriteLine("SVG saved as cmyka_example.svg");
    }
}
