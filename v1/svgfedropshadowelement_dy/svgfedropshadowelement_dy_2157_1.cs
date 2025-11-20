using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle so we can see the effect
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "shadow");
        doc.RootElement.AppendChild(filter);

        // 4. Create the <feDropShadow> primitive
        var dropShadow = (SVGFEDropShadowElement)doc.CreateElement("feDropShadow");
        dropShadow.SetAttribute("dx", "5");   // horizontal offset
        dropShadow.SetAttribute("dy", "8");   // vertical offset (the one we will read)
        dropShadow.SetAttribute("stdDeviation", "3"); // blur radius
        dropShadow.SetAttribute("flood-color", "black");
        filter.AppendChild(dropShadow);

        // 5. Apply the filter to the rectangle
        rect.SetAttribute("filter", "url(#shadow)");

        // 6. Read the vertical offset via the Dy property
        SVGAnimatedNumber dyAnim = dropShadow.Dy;          // property from the API
        float dyValue = dyAnim.BaseVal;                    // actual numeric value
        Console.WriteLine($"feDropShadow dy = {dyValue}");

        // 7. (optional) Save the SVG to see the result
        doc.Save("DropShadow.svg");
    }
}
