using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Document, Element, etc.)

class OwnerDocumentDemo
{
    static void Main()
    {
        // 1. Load an SVG file into a Document object.
        Document svgDoc = new Document("sample.svg");

        // 2. Get the root <svg> element (the first child of the document).
        Element rootElement = svgDoc.DocumentElement;   // DocumentElement is the <svg> node

        // 3. Retrieve the owner document from the element.
        Document owner = rootElement.OwnerDocument;

        // 4. Verify that the owner is the same instance we loaded.
        Console.WriteLine($"owner == svgDoc ? {ReferenceEquals(owner, svgDoc)}"); // prints True

        // 5. Demonstrate that a Document’s OwnerDocument is null.
        Console.WriteLine($"svgDoc.OwnerDocument is null? {svgDoc.OwnerDocument == null}"); // prints True
    }
}
