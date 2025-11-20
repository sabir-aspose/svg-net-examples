using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Load an SVG document (the constructor that accepts a string
        //    with SVG markup is part of Aspose.SVG – the document is now
        //    populated with element nodes).
        // ------------------------------------------------------------
        string svg = @"
            <svg xmlns='http://www.w3.org/2000/svg'>
                <rect width='100' height='100' fill='red'/>
                <circle cx='50' cy='50' r='40' fill='green'/>
                <text x='10' y='20'>Hello</text>
            </svg>";

        Document doc = new Document(svg);   // document now has three element children

        // ------------------------------------------------------------
        // 2. Get the last element child of the document.
        // ------------------------------------------------------------
        Element lastElement = doc.LastElementChild;

        // ------------------------------------------------------------
        // 3. Use the element – here we simply print its tag name.
        // ------------------------------------------------------------
        if (lastElement != null)
        {
            // Element.LocalName is the tag name (e.g. "rect", "circle", "text").
            Console.WriteLine($"Last element tag: {lastElement.LocalName}");
        }
        else
        {
            Console.WriteLine("The document contains no element children.");
        }
    }
}
