using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // IStorage lives in this namespace

class Program
{
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Load an SVG document (any SVG file will do)
        // ------------------------------------------------------------
        var doc = new SVGDocument("example.svg");

        // ------------------------------------------------------------
        // 2. Obtain the IStorage object.
        //    The exact property that returns IStorage depends on the
        //    scenario (e.g. document.Storage, element.Storage, etc.).
        //    Here we assume a generic accessor called `Storage`.
        // ------------------------------------------------------------
        IStorage storage = doc.Storage;   // <-- replace with the real accessor

        // ------------------------------------------------------------
        // 3. Inspect the storage before clearing
        // ------------------------------------------------------------
        Console.WriteLine($"Items before Clear: {storage.Length}");

        // (optional) read a known key – will be null/empty if the key does not exist
        string existing = storage.GetItem("myKey");
        Console.WriteLine($"myKey = {existing ?? "<null>"}");

        // ------------------------------------------------------------
        // 4. Remove every entry
        // ------------------------------------------------------------
        storage.Clear();

        // ------------------------------------------------------------
        // 5. Verify that the storage is now empty
        // ------------------------------------------------------------
        Console.WriteLine($"Items after Clear: {storage.Length}");
    }
}
