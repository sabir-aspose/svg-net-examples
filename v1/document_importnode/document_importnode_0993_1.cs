using Aspose.Svg;
using Aspose.Svg.Dom;

class ImportNodeDemo
{
    static void Main()
    {
        // 1. Load the source SVG that contains the element we want to copy.
        Document sourceDoc = new Document("source.svg");

        // 2. Create an empty target document (it will contain only the <svg> root).
        Document targetDoc = new Document();

        // 3. Locate a node in the source document – e.g. the first <rect>.
        Node rectNode = sourceDoc.GetElementsByTagName("rect")[0];

        // 4. Import the node into the target document (deep = true copies its children, if any).
        Node importedRect = targetDoc.ImportNode(rectNode, true);

        // 5. Find the root <svg> element of the target document.
        Node targetRoot = targetDoc.GetElementsByTagName("svg")[0];

        // 6. Append the imported node to the target document’s root.
        targetRoot.AppendChild(importedRect);

        // (Optional) Save the merged SVG – the Save method is part of the Document API.
        targetDoc.Save("merged.svg");
    }
}
