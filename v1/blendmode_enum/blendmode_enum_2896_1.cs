using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // for BlendMode enum

class BlendModeDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a blue rectangle (background)
        var bgRect = doc.CreateElement("rect");
        bgRect.SetAttribute("x", "0");
        bgRect.SetAttribute("y", "0");
        bgRect.SetAttribute("width", "200");
        bgRect.SetAttribute("height", "200");
        bgRect.SetAttribute("fill", "blue");
        doc.RootElement.AppendChild(bgRect);

        // 3. Add a red rectangle that will be blended with the background
        var topRect = doc.CreateElement("rect");
        topRect.SetAttribute("x", "50");
        topRect.SetAttribute("y", "50");
        topRect.SetAttribute("width", "200");
        topRect.SetAttribute("height", "200");
        topRect.SetAttribute("fill", "red");

        // 4. Apply the BlendMode enum – here we use Multiply
        //    This sets the SVG attribute: mix-blend-mode="multiply"
        topRect.Style.BlendMode = BlendMode.Multiply;

        doc.RootElement.AppendChild(topRect);

        // 5. Save the SVG to a file
        doc.Save("BlendModeExample.svg");
        Console.WriteLine("SVG with BlendMode saved.");
    }
}
