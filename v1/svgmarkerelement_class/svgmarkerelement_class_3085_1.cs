using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class MarkerDemo
{
    static void Main()
    {
        // 1️⃣  Create a builder for a <marker> element
        var markerBuilder = new SVGMarkerElementBuilder();

        // 2️⃣  Set required marker attributes (the Attributes map is part of SVGElement)
        markerBuilder.Attributes["id"]           = "arrow";
        markerBuilder.Attributes["markerWidth"] = "10";
        markerBuilder.Attributes["markerHeight"]= "10";
        markerBuilder.Attributes["refX"]        = "0";
        markerBuilder.Attributes["refY"]        = "5";
        markerBuilder.Attributes["orient"]     = "auto";

        // 3️⃣  Build the SVGMarkerElement instance
        SVGMarkerElement marker = markerBuilder.Build();

        // 4️⃣  Read some information from the created marker
        Console.WriteLine($"Base URI          : {marker.BaseURI}");
        Console.WriteLine($"Child element count: {marker.ChildElementCount}");

        // 5️⃣  List all attributes that were set
        foreach (var attr in marker.Attributes)
            Console.WriteLine($"Attribute {attr.Name} = {attr.Value}");

        // 6️⃣  (Optional) enumerate child elements – none in this minimal example
        foreach (var child in marker.Children)
            Console.WriteLine($"Child element: {child.NodeName}");
    }
}
