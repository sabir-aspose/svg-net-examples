using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // DOM types (Node, Element, etc.)
using Aspose.Svg.Dom.Traversal.Filters; // NodeFilter, INodeFilter

// 1. Load an SVG file (replace the path with your own file)
SvgDocument doc = new SvgDocument("sample.svg");

// 2. Custom filter – accept only <circle> elements
class CircleOnlyFilter : NodeFilter
{
    // The DOM will call this method during traversal
    public override short AcceptNode(Node n)
    {
        // If the node is an Element and its tag name is "circle"
        if (n is Element elem && string.Equals(elem.TagName, "circle", StringComparison.OrdinalIgnoreCase))
            return FILTER_ACCEPT;   // <-- tell the walker to return this node
        return FILTER_REJECT;       // otherwise reject it
    }
}

// 3. Use the filter on the root's children
var filter = new CircleOnlyFilter();
Node root = doc.RootElement;               // <svg> element

Console.WriteLine("Accepted nodes:");
foreach (Node child in root.ChildNodes)
{
    // The filter decides whether this node is accepted
    if (filter.AcceptNode(child) == NodeFilter.FILTER_ACCEPT)
    {
        // At this point we know the node is a <circle>
        Console.WriteLine($"  - <{((Element)child).TagName}> with id='{child.GetAttribute("id")}'");
    }
}
