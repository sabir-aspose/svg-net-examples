using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class MyElementFilter : NodeFilter
{
    // Accept only <rect> elements – the filter logic itself is not the focus here
    public override short AcceptNode(Node node)
    {
        return node is Element el && el.TagName.Equals("rect", StringComparison.OrdinalIgnoreCase)
               ? FILTER_ACCEPT
               : FILTER_REJECT;
    }

    // Return the ECMAScript object type for this filter
    public override Type GetPlatformType()
    {
        // The base implementation already returns the correct type,
        // but we can expose it explicitly if we need it elsewhere.
        return base.GetPlatformType();
    }
}

class Program
{
    static void Main()
    {
        // Create an instance of the custom filter
        var filter = new MyElementFilter();

        // Retrieve the ECMAScript‑object‑type information
        Type jsType = filter.GetPlatformType();

        Console.WriteLine($"ECMAScript object type for the filter: {jsType.FullName}");
    }
}
