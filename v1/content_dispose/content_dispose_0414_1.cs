using System;
using Aspose.Svg.Net;   // Content lives in this namespace

class Program
{
    static void Main()
    {
        // Create a Content object (the real‑world code would obtain it from
        // an SVG document, a request, etc.; here we just instantiate it).
        var content = new Content();

        // ----- use the content object here -----
        // (e.g., read its data, inspect headers, etc.)

        Console.WriteLine("Content object created.  Disposing now...");

        // Explicitly free unmanaged resources
        content.Dispose();

        // After Dispose you must not use 'content' any further.
        Console.WriteLine("Content disposed.");
    }
}
