using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> container (required for filters)
        var defs = (SVGDefsElement)doc.CreateElementNS(SVGNamespace, "defs");
        doc.RootElement.AppendChild(defs);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace, "filter");
        filter.SetAttribute("id", "myFlood");
        // set the width attribute (the value we want to inspect)
        filter.SetAttribute("width", "120");   // 120 px by default
        defs.AppendChild(filter);

        // 4. Add the <feFlood> primitive inside the filter
        var feFlood = (SVGFEFloodElement)doc.CreateElementNS(SVGNamespace, "feFlood");
        feFlood.SetAttribute("flood-color", "red");
        filter.AppendChild(feFlood);

        // 5. Read the width via the Width property
        SVGAnimatedLength animatedWidth = feFlood.Width;          // <-- the API we are discussing
        float widthValue = animatedWidth.BaseVal.Value;          // numeric part
        UnitType widthUnit = animatedWidth.BaseVal.UnitType;     // unit (px, %, etc.)

        Console.WriteLine($"<feFlood> width = {widthValue}{widthUnit}");
        // Output: <feFlood> width = 120Px
    }
}
