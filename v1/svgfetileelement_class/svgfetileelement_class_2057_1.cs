using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SVGDocument();

        // 2. Create a <filter> element that will hold the filter primitives
        var filter = (SVGFilterElement)svgDoc.CreateElement("filter");
        filter.SetAttribute("id", "myTileFilter");
        filter.SetAttribute("x", "0");
        filter.SetAttribute("y", "0");
        filter.SetAttribute("width", "200%");
        filter.SetAttribute("height", "200%");

        // 3. Create the <feTile> element
        var feTile = new SVGFETileElement();

        // 4. Set standard filter‑primitive attributes via the Attributes map
        // (the map behaves like a dictionary of name/value strings)
        feTile.Attributes["in"] = "SourceGraphic";   // input to tile
        feTile.Attributes["result"] = "tiled";       // name of the output

        // 5. Add the <feTile> primitive to the filter
        filter.AppendChild(feTile);

        // 6. Attach the filter to the root <svg> element
        svgDoc.RootElement.AppendChild(filter);

        // 7. Use the filter on a simple rectangle so we can see the effect
        var rect = (SVGRectElement)svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myTileFilter)");
        svgDoc.RootElement.AppendChild(rect);

        // 8. Optional: inspect some properties of the <feTile> element
        Console.WriteLine($"Base URI: {feTile.BaseURI}");
        Console.WriteLine($"Child elements count: {feTile.ChildElementCount}");

        // 9. Save the SVG file
        svgDoc.Save("TileFilterExample.svg");

        // 10. Clean up
        feTile.Dispose();
        filter.Dispose();
        svgDoc.Dispose();
    }
}
