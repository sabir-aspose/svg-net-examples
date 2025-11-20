using System;
using Aspose.Svg;                 // Core SVG namespace
using Aspose.Svg.Dom;            // IStorage lives here

class Program
{
    static void Main()
    {
        // Load any SVG document (the storage is attached to the document)
        var doc = new SVGDocument("sample.svg");

        // The document implements IStorage – we can cast it
        IStorage storage = (IStorage)doc;

        // 1. Add a value
        storage.SetItem("author", "John Doe");

        // 2. Retrieve the value
        string author = storage.GetItem("author");
        Console.WriteLine($"Author: {author}");

        // 3. Overwrite the same key
        storage.SetItem("author", "Jane Smith");
        Console.WriteLine($"Updated author: {storage.GetItem("author")}");

        // 4. Remove the key
        storage.RemoveItem("author");
        Console.WriteLine($"After removal: {storage.GetItem("author") ?? "null"}");

        // 5. (optional) clear all items
        storage.Clear();
    }
}
