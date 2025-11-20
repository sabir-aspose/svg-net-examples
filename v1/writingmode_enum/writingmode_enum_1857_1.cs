using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Choose a writing mode.
        // Imagine we want vertical text that reads from left to right.
        WritingMode mode = WritingMode.VerticalLr;

        // 2️⃣ Create a simple SVG document (the constructor is part of Aspose.Svg).
        SvgDocument doc = new SvgDocument();

        // 3️⃣ Build a <text> element and apply the chosen writing mode.
        // The builder pattern is used throughout Aspose.Svg; the SetWritingMode
        // method accepts a WritingMode enum value.
        var textBuilder = new SvgBuilder()
            .CreateText("Hello, world!")
            .SetPosition(50, 100)          // x=50, y=100 (pixels)
            .SetWritingMode(mode);         // <-- enum usage

        // 4️⃣ Add the built element to the document.
        doc.RootNode.AppendChild(textBuilder.Build());

        // 5️⃣ Save the SVG to a file.
        doc.Save("vertical_text.svg");
        Console.WriteLine("SVG saved with writing mode: " + mode);
    }
}
