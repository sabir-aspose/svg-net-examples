using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG file
        var doc = new SVGDocument("sample.svg");

        // Create an empty fragment
        DocumentFragment frag = doc.CreateDocumentFragment();

        // Fill the fragment with some SVG markup (a red circle)
        frag.InnerHTML = "<circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\" />";

        // Verify what we have – number of child elements and their outer HTML
        Console.WriteLine($"Child count: {frag.ChildElementCount}");
        Console.WriteLine($"Fragment outer HTML: {frag.OuterHTML}");

        // Append the fragment to the root <svg> element
        doc.RootElement.AppendChild(frag);

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
