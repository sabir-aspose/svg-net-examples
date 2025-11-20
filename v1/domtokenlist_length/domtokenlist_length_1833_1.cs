using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;            // Element, Document
using Aspose.Svg.Collections;    // DOMTokenList

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // The ClassList property gives a live DOMTokenList for the "class" attribute
        DOMTokenList classList = root.ClassList;

        // Add a few class tokens
        classList.Add("shape", "highlight", "selected");

        // Use Length to find out how many tokens we have
        uint tokenCount = classList.Length;

        Console.WriteLine($"Number of class tokens on <svg>: {tokenCount}");
        // Output: Number of class tokens on <svg>: 3

        // (Optional) iterate over the tokens
        for (uint i = 0; i < tokenCount; i++)
        {
            Console.WriteLine($"Token {i}: {classList[i]}");
        }
    }
}
