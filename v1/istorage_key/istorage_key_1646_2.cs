using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // IStorage lives in this namespace

class Program
{
    static void Main()
    {
        // Load an SVG file – the document implements IStorage
        var doc = new SVGDocument("sample.svg");

        // Cast the document to IStorage (SVGDocument implements IStorage)
        IStorage storage = doc;

        // Enumerate all stored items
        for (long i = 0; ; i++)
        {
            // Get the name of the i‑th key; null means we reached the end
            string key = storage.Key(i);
            if (key == null)
                break;

            // Retrieve the value associated with the key
            string value = storage.GetItem(key);
            Console.WriteLine($"[{i}] {key} = {value}");
        }
    }
}
