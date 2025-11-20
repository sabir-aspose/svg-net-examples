using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // DOM classes (Element, etc.)

class Program
{
    static void Main()
    {
        // 1️⃣ Load a simple SVG document from a string.
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg'>
            <rect id='myRect' width='120' height='80' fill='green' stroke='black'/>
        </svg>";

        // Create a new SVG document and parse the SVG markup.
        var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 2️⃣ Find the <rect> element we want to modify.
        //    QuerySelector is available on Element (and on the document root).
        Element rect = document.RootElement.QuerySelector("rect");

        // 3️⃣ Remove the "fill" attribute from the rectangle.
        rect.RemoveAttribute("fill");

        // 4️⃣ (Optional) Save the modified SVG to see the result.
        document.Save("modified.svg");

        Console.WriteLine("The 'fill' attribute has been removed.");
    }
}
