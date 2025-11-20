using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG document (any simple file will do)
        var doc = new Document("sample.svg");

        // Create a new DocumentFragment and fill it with two sibling elements
        var fragment = doc.CreateDocumentFragment();               // DocumentFragment instance
        fragment.InnerHTML = @"
            <rect id='r1' width='50' height='50' fill='red'/>
            <circle id='c1' cx='80' cy='30' r='20' fill='green'/>
        ";

        // The first child element inside the fragment (the <rect>)
        Element first = fragment.FirstElementChild;

        // The element that follows it (the <circle>)
        Element next = first.NextElementSibling;

        // Output the tag names – you should see "rect" and "circle"
        Console.WriteLine($"First element tag : {first.NodeName}");
        Console.WriteLine($"Next sibling tag : {(next != null ? next.NodeName : "null")}");
    }
}
