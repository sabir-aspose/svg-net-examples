using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // A filter that accepts only DocumentType nodes.
    class DocTypeOnlyFilter : NodeFilter
    {
        // Accept the node when its type matches SHOW_DOCUMENT_TYPE,
        // otherwise reject it.
        public override short AcceptNode(Node node)
        {
            return node.NodeType == NodeFilter.SHOW_DOCUMENT_TYPE
                ? FILTER_ACCEPT
                : FILTER_REJECT;
        }

        // Required override – returns the CLR type of this filter.
        public override Type GetPlatformType() => typeof(DocTypeOnlyFilter);
    }

    static void Main()
    {
        // Load an SVG file that contains a DOCTYPE declaration.
        SvgDocument svg = new SvgDocument("sample.svg");

        // Create a TreeWalker that starts at the document root,
        // uses the SHOW_DOCUMENT_TYPE mask and our custom filter.
        // (The CreateTreeWalker method is part of Aspose.SVG's DOM API.)
        TreeWalker walker = svg.CreateTreeWalker(
            root: svg,                         // start node
            whatToShow: NodeFilter.SHOW_DOCUMENT_TYPE, // mask
            filter: new DocTypeOnlyFilter(),   // our filter
            entityReferenceExpansion: false); // not needed here

        // Move to the first (and only) matching node.
        Node docTypeNode = walker.CurrentNode;

        // If a DOCTYPE exists, its name can be inspected.
        if (docTypeNode != null)
        {
            Console.WriteLine("Document type found: " + docTypeNode.NodeName);
        }
        else
        {
            Console.WriteLine("No DocumentType node in this SVG.");
        }
    }
}
