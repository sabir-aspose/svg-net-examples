using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the TextAnchor enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element at (150,100).
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "150");
        text.SetAttribute("y", "100");
        text.TextContent = "Hello, Aspose.SVG!";

        // 3. Choose the horizontal alignment with the TextAnchor enum.
        TextAnchor anchor = TextAnchor.Middle;   // centre the text on (150,100)

        // 4. Apply the enum value to the SVG attribute.
        //    The enum name must be converted to the SVG keyword (lower‑case).
        text.SetAttribute("text-anchor", anchor.ToString().ToLower());

        // 5. Append the text node to the document root.
        doc.RootElement.AppendChild(text);

        // 6. Save the SVG file.
        doc.Save("TextAnchorDemo.svg");
        Console.WriteLine("SVG created – open TextAnchorDemo.svg to see the result.");
    }
}
