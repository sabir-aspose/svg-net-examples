using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Create a <defs> section to hold filter definitions.
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);

        // 3. Build an <feDropShadow> filter primitive.
        //    Only the constructor is documented; other setters (e.g., Dx, Dy) are not shown.
        var dropShadowBuilder = new SVGFEDropShadowElementBuilder();

        // If a Dy setter existed, it would look something like:
        // dropShadowBuilder.Dy(4);   // (vertical offset of the shadow)

        // 4. Add the built element to a <filter> and then to <defs>.
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myDropShadow");
        filter.AppendChild(dropShadowBuilder.Build());

        defs.AppendChild(filter);

        // 5. Apply the filter to a simple rectangle.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myDropShadow)");
        doc.Root.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("DropShadowExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
