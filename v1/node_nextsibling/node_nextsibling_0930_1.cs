using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SvgDocument();
        doc.Load("sample.svg");               // <-- your SVG file

        // Suppose we are interested in the first <rect> element.
        // (Any method that gives you a Node can be used – GetElementsByTagName,
        // query selector, etc.  Here we use GetElementsByTagName for brevity.)
        Node firstRect = doc.GetElementsByTagName("rect")[0];

        Console.WriteLine("Starting node: " + firstRect.NodeName);

        // Walk forward through the sibling chain using NextSibling
        Node sibling = firstRect.NextSibling;
        while (sibling != null)
        {
            Console.WriteLine("Next sibling: " + sibling.NodeName);
            sibling = sibling.NextSibling;   // move to the following sibling
        }
    }
}
