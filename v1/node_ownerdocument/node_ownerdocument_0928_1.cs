using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class OwnerDocumentDemo
{
    static void Main()
    {
        // 1. Load an SVG file into a Document.
        Document svgDoc = new Document("sample.svg");

        // 2. Find the first <rect> element in the document.
        Element rect = svgDoc.QuerySelector("rect");

        // 3. Get the Document that owns this node.
        Document owner = rect.OwnerDocument;   // <-- OwnerDocument property

        // 4. Verify that the owner is the same instance we loaded.
        Console.WriteLine(object.ReferenceEquals(svgDoc, owner)
            ? "OwnerDocument matches the loaded document."
            : "OwnerDocument is different (unexpected).");

        // 5. Create a new <circle> element using the owner document.
        Element circle = owner.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "30");
        circle.SetAttribute("fill", "red");

        // 6. Append the new element to the root <svg>.
        owner.DocumentElement.AppendChild(circle);

        // 7. Save the modified SVG.
        owner.Save("sample_modified.svg");
    }
}
