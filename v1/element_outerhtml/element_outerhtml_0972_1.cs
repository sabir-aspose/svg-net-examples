using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;             // DOM classes (Element, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document.
        // (The constructor that accepts a file path is part of Aspose.SVG – assumed to exist.)
        var doc = new SvgDocument("input.svg");

        // 2. Obtain a reference to an element.
        // Here we use the first child of the root element as an example.
        // Any method that returns an Element (e.g., GetElementById, GetElementsByTagName) can be used.
        Element element = doc.RootElement.FirstChild as Element;

        if (element == null)
        {
            Console.WriteLine("No element found.");
            return;
        }

        // 3. Read the complete markup of the element.
        string originalHtml = element.OuterHTML;
        Console.WriteLine("Original OuterHTML:");
        Console.WriteLine(originalHtml);

        // 4. Replace the element with a new one by setting OuterHTML.
        // The supplied string must be a well‑formed SVG fragment.
        element.OuterHTML = "<rect x=\"10\" y=\"10\" width=\"80\" height=\"40\" fill=\"green\"/>";

        // 5. Save the modified SVG.
        doc.Save("output.svg");
        Console.WriteLine("Element replaced and document saved as output.svg");
    }
}
