using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // IElementTraversal lives here

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // The root <svg> element
        Element root = doc.DocumentElement;

        // Cast the element to the traversal interface
        IElementTraversal traversal = (IElementTraversal)root;

        // 1️⃣ How many element children does the root have?
        Console.WriteLine($"Root has {traversal.ChildElementCount} element child(ren).");

        // 2️⃣ Get the first element child and print its type/name
        Element firstChild = traversal.FirstElementChild;
        if (firstChild != null)
        {
            // Most Element implementations expose a TagName (e.g. "rect", "g", "path")
            Console.WriteLine($"First child tag: {firstChild.TagName}");
        }
        else
        {
            Console.WriteLine("Root has no element children.");
        }

        // Optional: walk the remaining siblings using NextElementSibling (available in the full API)
        // while (firstChild != null)
        // {
        //     Console.WriteLine($"- {firstChild.TagName}");
        //     firstChild = (Element)firstChild.NextElementSibling;
        // }
    }
}
