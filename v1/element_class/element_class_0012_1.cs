using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a <rect> element via the document factory
        Element rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");

        // 3. Assign a CSS class to the element
        rect.ClassName = "highlight";               // same as class="highlight"
        // or: rect.ClassList.Add("highlight");

        // 4. Append the rectangle to the root <svg> element
        doc.DocumentElement.AppendChild(rect);

        // 5. Later – find all elements that have the class "highlight"
        HTMLCollection highlighted = doc.DocumentElement.GetElementsByClassName("highlight");
        Console.WriteLine($"Found {highlighted.Length} element(s) with class 'highlight'.");

        // 6. Save the SVG (optional)
        doc.Save("output.svg");
    }
}
