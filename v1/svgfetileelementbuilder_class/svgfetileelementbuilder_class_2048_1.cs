using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Create a <filter> element that will hold the filter primitives.
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "tileFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feTile> element with the builder.
        var tileBuilder = new SVGFETileElementBuilder();   // default ctor
        // (optional) add a script to the element – the exact signature is not shown in the docs,
        // but the method exists, so we call it with a simple script string.
        tileBuilder.AddScript("console.log('feTile created');");

        // 4. Create the concrete element and attach it to the filter.
        var feTile = tileBuilder.Build(doc) as SVGFETileElement;
        filter.AppendChild(feTile);

        // 5. (Optional) Use the filter on a rectangle to see the effect.
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#tileFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("FETileExample.svg");
        Console.WriteLine("SVG with <feTile> filter saved.");
    }
}
