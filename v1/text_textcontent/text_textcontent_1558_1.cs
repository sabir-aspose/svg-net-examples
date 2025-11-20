using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Create the root <svg> element and add it to the document
        var svgRoot = doc.CreateElement("svg");
        doc.AppendChild(svgRoot);

        // 3. Create a <text> element
        var textElem = doc.CreateElement("text");
        textElem.SetAttribute("x", "10");
        textElem.SetAttribute("y", "30");

        // 4. Write text using TextContent
        textElem.TextContent = "Hello Aspose.SVG!";

        // 5. Add the <text> element to the SVG tree
        svgRoot.AppendChild(textElem);

        // 6. Read back the text
        Console.WriteLine("Original text: " + textElem.TextContent);

        // 7. Change the text
        textElem.TextContent = "Updated text";

        Console.WriteLine("After update: " + textElem.TextContent);

        // 8. Save the SVG file
        doc.Save("output.svg");
    }
}
