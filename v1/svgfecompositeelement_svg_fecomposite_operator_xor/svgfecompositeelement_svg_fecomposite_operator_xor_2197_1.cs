using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SvgDocument();

        // 2. Create a <filter> element that will hold the feComposite primitive.
        var filter = doc.CreateElement("filter") as SvgFilterElement;
        filter.Id = "xorFilter";

        // 3. Build the <feComposite> element and set its operator to XOR.
        //    The builder uses the CompositeOperator enum; the enum value Xor
        //    corresponds to SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_XOR.
        var feComposite = new SVGFECompositeElementBuilder()
                              .Operator(CompositeOperator.Xor)   // ← sets operator="xor"
                              .Build();                         // returns SVGFECompositeElement

        // 4. Add the primitive to the filter and the filter to <defs>.
        filter.AppendChild(feComposite);
        var defs = doc.CreateElement("defs") as SvgDefsElement;
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Apply the filter to a shape (a simple rectangle in this case).
        var rect = doc.CreateElement("rect") as SvgRectElement;
        rect.X = 10; rect.Y = 10; rect.Width = 180; rect.Height = 100;
        rect.Fill = new SvgPaintServer("red");
        rect.SetAttribute("filter", "url(#xorFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the result.
        doc.Save("xor-filter-example.svg");
    }
}
