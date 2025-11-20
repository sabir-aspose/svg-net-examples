using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be filtered
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "myOffset");
        doc.RootElement.AppendChild(filter);

        // 4. Add an <feOffset> primitive inside the filter
        var feOffset = doc.CreateElement("feOffset") as SVGFEOffsetElement;
        // – tell the primitive to use the original graphic as input
        //   (the SVGAnimatedString returned by In1 can be set via its ToString())
        feOffset.In1 = new SVGAnimatedString("SourceGraphic");
        // – set the offset values (dx, dy are regular attributes)
        feOffset.SetAttribute("dx", "20");
        feOffset.SetAttribute("dy", "20");
        // – give the result a name so it can be referenced later
        feOffset.Result = new SVGAnimatedString("offsetResult");
        filter.AppendChild(feOffset);

        // 5. Apply the filter to the rectangle
        rect.SetAttribute("filter", "url(#myOffset)");

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("OffsetExample.svg");

        // 7. Read back the In1 value and print it
        Console.WriteLine("feOffset In1 = " + feOffset.In1.ToString());
    }
}
