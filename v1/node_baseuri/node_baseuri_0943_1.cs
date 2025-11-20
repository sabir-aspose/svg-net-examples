using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Node, SvgDocument, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file from disk – the document becomes the root node.
        SvgDocument doc = new SvgDocument();
        doc.Load("sample.svg");               // sample.svg is located next to the exe

        // The document itself is a Node, so we can read its BaseURI.
        string docBase = doc.BaseURI;
        Console.WriteLine($"Document base URI: {docBase}");

        // Pick the first <image> element (if any) and read its BaseURI as well.
        SvgElement image = doc.GetElementsByTagName("image")[0] as SvgElement;
        if (image != null)
        {
            Console.WriteLine($"<image> node base URI: {image.BaseURI}");
        }
    }
}
