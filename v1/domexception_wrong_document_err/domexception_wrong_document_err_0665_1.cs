using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class WrongDocumentDemo
{
    static void Main()
    {
        // Create two independent SVG documents
        var docA = new SvgDocument();   // document that will own the node
        var docB = new SvgDocument();   // a different document

        // Create a simple element in docA
        var rect = docA.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");

        try
        {
            // Attempt to append the element that belongs to docA into docB
            // This triggers WRONG_DOCUMENT_ERR
            docB.RootElement.AppendChild(rect);
        }
        catch (DOMException ex) when (ex.Code == DOMException.WRONG_DOCUMENT_ERR)
        {
            Console.WriteLine("Caught WRONG_DOCUMENT_ERR:");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Message: {ex.Message}");
        }
    }
}
