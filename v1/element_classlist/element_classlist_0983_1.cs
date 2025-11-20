using System;
using Aspose.Svg;                // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // DOM classes (Element, DOMTokenList)

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file if needed)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element in the document
        var rect = (Element)doc.GetElementsByTagName("rect")[0];

        // -----------------------------------------------------------------
        // 1. Read the raw class attribute (string)
        Console.WriteLine("Class attribute: " + rect.ClassName);

        // 2. Access the live DOMTokenList via ClassList
        DOMTokenList classList = rect.ClassList;

        // 3. Enumerate the individual class tokens
        Console.WriteLine("Classes parsed by ClassList:");
        foreach (var token in classList)
        {
            Console.WriteLine(" - " + token);
        }

        // 4. Modify the class attribute – the change is reflected in ClassList
        rect.ClassName = "highlight selected";

        Console.WriteLine("\nAfter changing ClassName:");
        Console.WriteLine("Class attribute: " + rect.ClassName);
        Console.WriteLine("ClassList now contains:");
        foreach (var token in rect.ClassList)
        {
            Console.WriteLine(" * " + token);
        }
    }
}
