using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ElementNameFilter : NodeFilter
{
    private readonly string _nameToAccept;

    public ElementNameFilter(string name) => _nameToAccept = name;

    // Called by TreeWalker/NodeIterator for each node.
    public override short AcceptNode(Node node)
    {
        // Accept only element nodes whose tag name matches _nameToAccept.
        if (node is Element elem && elem.TagName.Equals(_nameToAccept, StringComparison.OrdinalIgnoreCase))
            return FILTER_ACCEPT;   // return the node
        return FILTER_REJECT;       // skip the node (and its children for TreeWalker)
    }

    // Required override – not used in this simple example.
    public override Type GetPlatformType() => typeof(ElementNameFilter);
}

class Program
{
    static void Main()
    {
        // Load an SVG document.
        var doc = new SvgDocument("sample.svg");

        // Create a TreeWalker that starts at the document root.
        var walker = doc.CreateTreeWalker(doc.Root);

        // Attach our custom filter – we want only <circle> elements.
        walker.Filter = new ElementNameFilter("circle");

        // Walk the tree and print the accepted nodes.
        for (Node n = walker.CurrentNode; n != null; n = walker.NextNode())
        {
            Console.WriteLine($"Found <{((Element)n).TagName}> with id='{((Element)n).Id}'");
        }
    }
}
