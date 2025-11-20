using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with a real file path or SVG string)
        Document doc = new Document("sample.svg");

        // By default strict checking is on (true)
        Console.WriteLine($"Strict checking (default): {doc.StrictErrorChecking}");

        // Disable strict error checking
        doc.StrictErrorChecking = false;
        Console.WriteLine($"Strict checking (now): {doc.StrictErrorChecking}");

        // Example operation that could raise a DOMException when strict checking is true:
        // Attempt to insert a <rect> element as a child of the document node (illegal in SVG).
        // With strict checking disabled the operation succeeds silently.
        var rect = doc.CreateElement("rect");
        try
        {
            // This would normally throw DOMException.WRONG_DOCUMENT_ERR or VALIDATION_ERR
            doc.InsertBefore(rect, doc.FirstChild);
            Console.WriteLine("Inserted <rect> without exception because strict checking is off.");
        }
        catch (DOMException ex)
        {
            Console.WriteLine($"DOMException caught: code={ex.Code}");
        }

        // (Optional) Save the modified SVG
        doc.Save("output.svg");
    }
}
