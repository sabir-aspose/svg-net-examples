using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣  Create a tiny SVG document in memory
        var doc = new SvgDocument();

        // <svg> is created automatically as the root element
        Element root = doc.RootElement;               // the <svg> element

        // 2️⃣  Add two sibling elements inside the root
        Element first  = new Element("circle");       // <circle …/>
        Element second = new Element("rect");         // <rect …/>

        root.AppendChild(first);   // first child
        root.AppendChild(second);  // second child (will have a previous sibling)

        // 3️⃣  Use the interface to get the preceding element sibling
        INonDocumentTypeChildNode secondNode = (INonDocumentTypeChildNode)second;
        Element previous = secondNode.PreviousElementSibling;

        // 4️⃣  Show the result
        if (previous != null)
            Console.WriteLine($"Previous sibling tag: {previous.TagName}"); // → circle
        else
            Console.WriteLine("No preceding element sibling.");
    }
}
