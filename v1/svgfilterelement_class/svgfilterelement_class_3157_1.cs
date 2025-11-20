using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an empty SVG document (or create a new one)
        var doc = new SVGDocument();

        // 2. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.Attributes["id"] = "blurFilter";          // give it an id
        filter.Attributes["x"] = "0";
        filter.Attributes["y"] = "0";
        filter.Attributes["width"] = "200%";
        filter.Attributes["height"] = "200%";

        // 3. Add a simple primitive – <feGaussianBlur>
        var blur = (SVGFEGaussianBlurElement)doc.CreateElement("feGaussianBlur");
        blur.Attributes["in"] = "SourceGraphic";
        blur.Attributes["stdDeviation"] = "4";
        filter.AppendChild(blur);   // filter now has one child primitive

        // 4. Put the filter into <defs> (required for reuse)
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Create a rectangle and apply the filter
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.Attributes["x"] = "20";
        rect.Attributes["y"] = "20";
        rect.Attributes["width"] = "160";
        rect.Attributes["height"] = "160";
        rect.Attributes["fill"] = "steelblue";
        rect.Attributes["filter"] = "url(#blurFilter)";   // reference the filter
        doc.RootElement.AppendChild(rect);

        // 6. Save the result
        doc.Save("filter_example.svg");
    }
}
