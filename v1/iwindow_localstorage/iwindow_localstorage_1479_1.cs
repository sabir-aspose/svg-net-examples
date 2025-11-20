using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindow, IStorage

class Program
{
    static void Main()
    {
        // Load an SVG document – the document creates a window internally.
        SvgDocument doc = new SvgDocument();
        doc.Load("sample.svg");

        // The window that hosts the document.
        IWindow window = doc.Window;          // IWindow instance

        // Obtain the local‑storage object.
        IStorage storage = window.LocalStorage;

        // Store a value (key = "username", value = "Alice").
        storage.SetItem("username", "Alice");

        // Retrieve the value later.
        string user = storage.GetItem("username");
        Console.WriteLine($"Stored user: {user}");

        // Remove the entry.
        storage.RemoveItem("username");

        // Clear everything that may be in local‑storage for this window.
        storage.Clear();
    }
}
