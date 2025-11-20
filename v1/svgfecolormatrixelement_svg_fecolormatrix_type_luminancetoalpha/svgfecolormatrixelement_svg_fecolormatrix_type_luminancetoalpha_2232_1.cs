using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // 2. Build a <feColorMatrix> that uses the luminance‑to‑alpha operation
        var colorMatrixBuilder = new SVGFEColorMatrixElementBuilder()
            // No extra numeric values are required for this type
            .TypeAndValues(ColorMatrixOperation.LuminanceToAlpha);

        // 3. Create a <filter> element and add the primitive we just built
        var filterBuilder = new SVGFilterElementBuilder()
            .AddPrimitive(colorMatrixBuilder);

        // 4. Insert the filter definition into the document’s <defs> section
        var defs = doc.RootElement.GetElementsByTagName("defs")[0];
        defs.AppendChild(filterBuilder.Build());

        // 5. Apply the filter to a target element – here we use the first <image> element
        var target = (SVGElement)doc.RootElement.GetElementsByTagName("image")[0];
        target.SetAttribute("filter", $"url(#{filterBuilder.Id})");

        // 6. Save the result
        doc.Save("output.svg");
    }
}
