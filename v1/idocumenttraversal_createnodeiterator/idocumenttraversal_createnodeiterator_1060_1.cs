using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        IDOMImplementation impl = new Document().Implementation;
        Document doc = impl.CreateDocument(
            "http://www.w3.org/2000/svg",   // namespace URI
            "svg",                         // root element name
            null);                         // no doctype

        // 2. Add a few child elements so we have something to iterate over
        var root = doc.DocumentElement;               // <svg>
        root.AppendChild(doc.CreateElement("rect"));  // <rect>
        root.AppendChild(doc.CreateElement("circle")); // <circle>

        // 3. Get the traversal interface (the document itself implements it)
        IDocumentTraversal traversal = (IDocumentTraversal)doc;

        // 4. Create a NodeIterator that walks the whole subtree,
        //    showing all element nodes (NodeFilter.SHOW_ELEMENT = 0x1)
        NodeIterator iterator = traversal.CreateNodeIterator(
            root,                     // start from the <svg> element
            0x1,                      // whatToShow – only Element nodes
            null);                    // no custom filter

        // 5. Walk the nodes and print their qualified names
        Node node;
        while ((node = iterator.NextNode()) != null)
        {
            Console.WriteLine(node.NodeName);
        }

        // 6. (optional) detach the iterator when finished
        iterator.Detach();
    }
}
