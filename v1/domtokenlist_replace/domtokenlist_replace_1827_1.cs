using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;             // DOM elements
using Aspose.Svg.Collections;    // DOMTokenList

class Program
{
    static void Main()
    {
        // Load a simple SVG document (could be any valid SVG file)
        var doc = new SVGDocument("example.svg");

        // Get the first element that has a "class" attribute – for demo we use the root <svg>
        var element = doc.RootElement;               // Element type derives from Aspose.Svg.Dom.Element

        // The live DOMTokenList representing the “class” attribute
        DOMTokenList classList = element.ClassList;

        // Ensure the element starts with a known class
        classList.Add("old-class");
        Console.WriteLine($"Before replace: {classList.Value}");   // old-class

        // Replace "old-class" with "new-class"
        bool replaced = classList.Replace("old-class", "new-class");
        Console.WriteLine($"Replace succeeded? {replaced}");

        // Verify the change
        Console.WriteLine($"After replace: {classList.Value}");    // new-class

        // (Optional) Save the modified SVG
        doc.Save("example-modified.svg");
    }
}
