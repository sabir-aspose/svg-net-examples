using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (any valid SVG will work)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element that has a class attribute)
        var rect = (Element)doc.RootElement.GetElementsByTagName("rect")[0];

        // The live DOMTokenList that backs the "class" attribute
        DOMTokenList classList = rect.ClassList;

        // Add a few class tokens
        classList.Add("highlight", "selected", "editable");

        // Show the number of tokens
        Console.WriteLine($"Class list contains {classList.Length} tokens.");

        // Retrieve each token by its index using the Item indexer
        for (uint i = 0; i < classList.Length; i++)
        {
            string token = classList[i];          // <-- DOMTokenList.Item
            Console.WriteLine($"Token {i}: {token}");
        }

        // Example of an out‑of‑range index – returns null
        string missing = classList[10];
        Console.WriteLine(missing == null ? "Index 10 is out of range." : missing);
    }
}
