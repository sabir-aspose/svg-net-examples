using System;
using Aspose.Svg;                 // core SVG API
using Aspose.Svg.Collections;    // collection classes

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG from a string.
        const string svgContent =
            "<svg xmlns='http://www.w3.org/2000/svg'>" +
            "  <rect id='r1' width='100' height='50'/>" +
            "  <rect id='r2' width='80'  height='40'/>" +
            "  <circle id='c1' cx='150' cy='75' r='30'/>" +
            "</svg>";

        // SvgDocument is the entry point for the DOM.
        using var doc = new SvgDocument(svgContent);

        // 2. Obtain an HTMLCollection of all <rect> elements.
        //    (GetElementsByTagName returns HTMLCollection.)
        HTMLCollection rects = doc.RootElement.GetElementsByTagName("rect");

        // 3. Use Length, GetEnumerator and Element(string) members.
        Console.WriteLine($"Number of <rect> elements: {rects.Length}");

        foreach (var elem in rects)               // GetEnumerator() under the hood
        {
            // Each item is an Element; we can read its attributes.
            Console.WriteLine($"Rect id = {elem.GetAttribute("id")}");
        }

        // Retrieve the first <rect> directly by tag name.
        var firstRect = rects.Element("rect");
        Console.WriteLine($"First rect width = {firstRect.GetAttribute("width")}");
    }
}
