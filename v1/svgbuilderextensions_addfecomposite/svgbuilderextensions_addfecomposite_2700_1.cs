using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build the SVG root element.
        doc.Root
            // <svg …>
            .AddSvg(svg =>
            {
                // 3. Define a filter that will hold the feComposite.
                svg.AddFilter(filter =>
                {
                    // 4. Add an <feComposite> primitive.
                    //    The lambda receives a SVGFECompositeElementBuilder that you can
                    //    configure (operator, inputs, result, etc.).
                    filter.AddFeComposite(comp =>
                    {
                        // Example configuration – the exact property names are part of the
                        // SVGFECompositeElementBuilder API (not shown in the excerpt).
                        // comp.Operator = CompositeOperator.Over;
                        // comp.In = "SourceGraphic";
                        // comp.In2 = "BackgroundImage";
                        // comp.Result = "compositeResult";
                    });
                });

                // 5. Use the filter on a rectangle.
                svg.AddRect(rect =>
                {
                    rect.X = 10;
                    rect.Y = 10;
                    rect.Width = 180;
                    rect.Height = 80;
                    rect.Fill = "lightblue";

                    // Apply the filter defined above (its id is auto‑generated, e.g., "filter0").
                    // The exact method to reference the filter is part of the rectangle builder.
                    // rect.Filter = "url(#filter0)";
                });
            });

        // 6. Save the SVG file (optional – just to see the result).
        doc.Save("feComposite_example.svg");
    }
}
