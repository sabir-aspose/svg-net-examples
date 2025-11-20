using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Create an empty DocumentFragment
        DocumentFragment fragment = doc.CreateDocumentFragment();

        // Move the first two <rect> elements from the document into the fragment
        // (any Node can be appended; here we use AppendChild)
        for (int i = 0; i < 2; i++)
        {
            Element rect = (Element)doc.RootElement.GetElementsByTagName("rect")[i];
            fragment.AppendChild(rect);   // rect is removed from the original tree
        }

        // ----- Using DocumentFragment.Children -----
        // Children is an HTMLCollection of the element nodes inside the fragment
        Console.WriteLine($"Fragment contains {fragment.ChildElementCount} elements:");
        foreach (Element el in fragment.Children)
        {
            // Example: print the element name and its id attribute (if any)
            string id = el.GetAttribute("id");
            Console.WriteLine($"  <{el.NodeName}> id=\"{id}\"");
        }

        // You can also access the first element directly
        Element first = fragment.FirstElementChild;
        Console.WriteLine($"First child tag: {first?.NodeName}");
    }
}
