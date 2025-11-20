using System;
using Aspose.Svg;          // Namespace that contains IStorage

class Program
{
    static void Main()
    {
        // Assume you have a concrete storage implementation, e.g. MyStorage
        IStorage storage = new MyStorage();

        // Add an item first (method name is hypothetical)
        // storage.AddItem("logo.png", imageBytes);

        // Now remove the item by its key/name
        // The actual signature may differ – check the docs.
        storage.RemoveItem("logo.png");

        Console.WriteLine("Item removed from storage.");
    }
}

// ------------------------------------------------------------------
// Dummy implementation – replace with the real one from Aspose.SVG
public class MyStorage : IStorage
{
    // Example internal dictionary to hold items
    private readonly System.Collections.Generic.Dictionary<string, byte[]> _items
        = new System.Collections.Generic.Dictionary<string, byte[]>();

    public void RemoveItem(string key)
    {
        _items.Remove(key);
    }

    // Other IStorage members would go here...
}
