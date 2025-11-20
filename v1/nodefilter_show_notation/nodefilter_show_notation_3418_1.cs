using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowNotationDemo
{
    static void Main()
    {
        // Load an SVG document (any SVG will do – we only need the document object)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Obtain a Notation node from the document’s Doctype (if present)
        // (Notation nodes are stored in the DocumentType.Notations collection)
        DocumentType doctype = doc.Doctype;
        if (doctype == null || doctype.Notations.Count == 0)
        {
            Console.WriteLine("No notation nodes in this SVG.");
            return;
        }

        // Use the first notation as the root of the iterator
        Node notationRoot = doctype.Notations[0];

        // Create a NodeIterator that shows only notation nodes
        // The second argument is the whatToShow mask – we pass SHOW_NOTATION
        NodeIterator iterator = doc.CreateNodeIterator(
            notationRoot,
            NodeFilter.SHOW_NOTATION,
            null);   // no custom filter, accept everything

        // Walk through the iterator – the first (and only) node is the notation itself
        for (Node n = iterator.NextNode(); n != null; n = iterator.NextNode())
        {
            Console.WriteLine($"Notation name: {((Notation)n).Name}");
        }
    }
}
