using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowEntityDemo
{
    static void Main()
    {
        // Load an SVG that contains an Entity definition.
        // (In a real file the <entity> element would be present.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Obtain the Entity node that we want to start the walk from.
        // For the purpose of this demo we assume the first child is the entity.
        // (Any method that returns a Node can be used – the important part is that
        // the node’s type is Entity.)
        Node entityRoot = doc.FirstChild;   // <-- root is an Entity node

        // Create a TreeWalker that starts at the Entity node.
        // The second argument is the "whatToShow" mask – we pass SHOW_ENTITY.
        // No custom filter is needed, so we pass null.
        TreeWalker walker = new TreeWalker(
            entityRoot,               // root of the walk
            NodeFilter.SHOW_ENTITY,  // show Entity nodes
            null,                     // no additional filter
            false);                   // do not expand entity references

        // The first node returned by the walker is the Entity itself.
        Node firstNode = walker.CurrentNode;
        Console.WriteLine($"First node name: {firstNode.NodeName}");
    }
}
