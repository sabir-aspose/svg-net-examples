using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document
        var doc = new Document("input.svg");

        // 2. Retrieve the element whose id="myRect"
        Element rect = doc.GetElementById("myRect");

        if (rect != null)
        {
            // 3. Change an attribute – e.g., make the rectangle red
            rect.SetAttribute("fill", "red");
        }
        else
        {
            Console.WriteLine("Element with id='myRect' not found.");
        }

        // 4. Save the modified SVG
        doc.Save("output.svg");
    }
}
