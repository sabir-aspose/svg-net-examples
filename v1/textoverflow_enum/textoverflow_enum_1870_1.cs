using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var builder = new SvgDocumentBuilder();

        // 2. Add a <text> element at (10,30) with a very long string
        var text = builder
            .CreateText()
            .SetPosition(10, 30)
            .SetContent("This is a very long piece of text that will not fit")
            // 3. Choose how overflow is handled – Clip or Ellipsis
            .SetOverflow(TextOverflow.Ellipsis)   // try TextOverflow.Clip as well
            .Build();

        // 4. Append the text element to the root <svg>
        builder.Root.AppendChild(text);

        // 5. Save the SVG to a file
        builder.Save("text-overflow-example.svg");
        Console.WriteLine("SVG saved – open text-overflow-example.svg to see the result.");
    }
}
