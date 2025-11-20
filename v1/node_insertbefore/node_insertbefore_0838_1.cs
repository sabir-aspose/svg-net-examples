using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Get the root <svg> element (the document’s only child)
        SvgElement root = doc.RootElement;

        // 3. Create two <rect> elements
        SvgElement rect1 = doc.CreateElement("rect");
        rect1.SetAttribute("x", "10");
        rect1.SetAttribute("y", "10");
        rect1.SetAttribute("width", "80");
        rect1.SetAttribute("height", "40");
        rect1.SetAttribute("fill", "lightblue");

        SvgElement rect2 = doc.CreateElement("rect");
        rect2.SetAttribute("x", "20");
        rect2.SetAttribute("y", "20");
        rect2.SetAttribute("width", "80");
        rect2.SetAttribute("height", "40");
        rect2.SetAttribute("fill", "orange");

        // 4. Append the first rectangle – it becomes the only child
        root.AppendChild(rect1);

        // 5. Insert the second rectangle **before** the first one
        //    (rect1 is the reference child)
        root.InsertBefore(rect2, rect1);

        // 6. Save the result – rect2 now appears before rect1 in the SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG written to output.svg");
    }
}
