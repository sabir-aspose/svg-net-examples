using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Dom;                 // DOM objects (SvgDocument, SvgTextElement)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Create a <text> element
        var text = new SvgTextElement
        {
            X = new SvgLengthCollection { new SvgLength(50) },
            Y = new SvgLengthCollection { new SvgLength(80) },
            TextContent = "Baseline = Middle"
        };

        // 3. Apply the AlignmentBaseline enum
        //    This will generate: alignment-baseline="middle"
        text.AlignmentBaseline = AlignmentBaseline.Middle;

        // 4. Add the text to the document and save
        doc.RootElement.AppendChild(text);
        doc.Save("alignment-baseline.svg");
        Console.WriteLine("SVG saved.");
    }
}
