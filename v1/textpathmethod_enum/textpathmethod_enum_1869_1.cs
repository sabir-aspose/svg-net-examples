using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // for drawing objects
using Aspose.Svg.Builder;          // for the builder API
using Aspose.Svg.Dom;              // for DOM manipulation

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Define a simple curved path (the baseline for the text).
        var path = svgDoc.CreateElement<SvgPath>();
        path.SetAttribute("id", "myPath");
        path.SetAttribute("d", "M 10 80 Q 95 10 180 80"); // quadratic Bézier curve
        path.SetAttribute("stroke", "lightgray");
        path.SetAttribute("fill", "none");
        svgDoc.RootElement.AppendChild(path);

        // 3. Create a <text> element that will contain the <textPath>.
        var text = svgDoc.CreateElement<SvgText>();
        svgDoc.RootElement.AppendChild(text);

        // 4. Create the <textPath> element and link it to the path.
        var textPath = svgDoc.CreateElement<SvgTextPath>();
        textPath.SetAttribute("href", "#myPath");   // reference the path by its id
        textPath.TextContent = "Hello Aspose.SVG!";

        // 5. Choose how the text follows the path.
        //    Align = characters follow the curve orientation.
        //    Stretch = the whole string is stretched to fill the curve.
        textPath.SetAttribute("method", TextPathMethod.Align.ToString().ToLower());
        // If you want stretching instead, use:
        // textPath.SetAttribute("method", TextPathMethod.Stretch.ToString().ToLower());

        // 6. Append the <textPath> to the <text> element.
        text.AppendChild(textPath);

        // 7. Save the SVG to a file (or stream).
        svgDoc.Save("TextPathMethodExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
