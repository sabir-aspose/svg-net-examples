using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);

        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "dsFilter");
        defs.AppendChild(filter);

        // 3. Create the <feDropShadow> element
        var dropShadow = (SVGFEDropShadowElement)doc.CreateElement("feDropShadow");
        // (optional) set other attributes, e.g. stdDeviation
        dropShadow.SetStdDeviation(2.0f, 2.0f);
        filter.AppendChild(dropShadow);

        // 4. Access the X attribute via the X property
        SVGAnimatedLength xAnimated = dropShadow.X;          // SVGAnimatedLength
        // The SVGAnimatedLength overrides ToString(), which prints the current value
        Console.WriteLine($"feDropShadow X attribute = {xAnimated}");

        // 5. (optional) Save the SVG to see the generated markup
        doc.Save("dropShadow.svg");
    }
}
