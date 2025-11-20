using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file will do)
        var doc = new SVGDocument("sample.svg");

        // The SVGDocument exposes a Window object that implements IStorage.
        // Here we use the document's default view storage (localStorage‑like).
        IStorage storage = doc.DefaultView.Storage;

        // Store a value for demonstration purposes (using SetItem if available)
        // storage.SetItem("author", "John Doe");   // <-- only if SetItem exists

        // Retrieve the value associated with the key "author"
        string author = storage.GetItem("author");

        if (author != null)
            Console.WriteLine($"Author stored in SVG storage: {author}");
        else
            Console.WriteLine("Key \"author\" does not exist in the storage.");
    }
}
