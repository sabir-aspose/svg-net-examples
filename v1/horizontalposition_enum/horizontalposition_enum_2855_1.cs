using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Choose a horizontal position for the text
        HorizontalPosition hPos = HorizontalPosition.Center;

        // 2️⃣ Create a new SVG document
        var doc = new SvgDocument();

        // 3️⃣ Add a <text> element
        var text = new SvgTextElement
        {
            X = new SvgLength(50),   // X coordinate (will be adjusted by the anchor)
            Y = new SvgLength(30),
            TextContent = "Hello Aspose.SVG"
        };

        // 4️⃣ Map the enum to the SVG 'text-anchor' attribute
        switch (hPos)
        {
            case HorizontalPosition.Left:
                text.SetAttribute("text-anchor", "start");
                break;
            case HorizontalPosition.Center:
                text.SetAttribute("text-anchor", "middle");
                break;
            case HorizontalPosition.Right:
                text.SetAttribute("text-anchor", "end");
                break;
        }

        // 5️⃣ Add the text element to the document and save
        doc.RootElement.AppendChild(text);
        doc.Save("horizontal_position_example.svg");
        Console.WriteLine("SVG saved.");
    }
}
