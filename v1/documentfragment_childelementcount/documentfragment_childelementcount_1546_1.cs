using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (any valid SVG file)
        var doc = new Document("sample.svg");

        // 2. Create an empty DocumentFragment
        var fragment = new DocumentFragment();

        // 3. Add a couple of elements to the fragment.
        //    The DOM API provides CreateElement on the Document object.
        var rect  = doc.CreateElement("rect");
        var circle = doc.CreateElement("circle");

        // 4. Append the elements to the fragment.
        //    AppendChild is defined on the base Node class (available for DocumentFragment).
        fragment.AppendChild(rect);
        fragment.AppendChild(circle);

        // 5. Query the number of child *elements*.
        int elementCount = fragment.ChildElementCount;

        Console.WriteLine($"The fragment contains {elementCount} child element(s).");
        // Expected output: The fragment contains 2 child element(s).
    }
}
