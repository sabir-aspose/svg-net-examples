using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // for traversal interfaces if needed

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document instance
        var doc = new Document("sample.svg");

        // 2. Obtain the browsing context that owns this document
        IBrowsingContext context = doc.Context;

        // 3. Use the context – for example, get the active document
        Document activeDoc = context.ActiveDocument;

        // 4. From the context you can also reach the DOM implementation
        var domImpl = context.DOMImplementation;

        // 5. Print a few useful values
        Console.WriteLine($"Document URI : {activeDoc.BaseURI}");
        Console.WriteLine($"Context name : {context.Name}");
        Console.WriteLine($"Has window?  : {context.Window != null}");
    }
}
