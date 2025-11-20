using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <filter> element.
        var filterBuilder = svgDoc.RootElement
                                 .AddFilter(filter =>
                                 {
                                     // 3. Add an <feComposite> primitive.
                                     filter.AddFeComposite(comp =>
                                     {
                                         // Use the FilterInput enum to specify the two inputs.
                                         comp.In1 = FilterInput.SourceGraphic; // first input
                                         comp.In2 = FilterInput.SourceAlpha;   // second input
                                         comp.Operator = CompositeOperator.Over; // blend mode
                                     });
                                 });

        // 4. Give the filter an id so we can reference it.
        string filterId = "myCompositeFilter";
        filterBuilder.Id(filterId);

        // 5. Add a rectangle that uses the filter.
        svgDoc.RootElement.AddRect(rect =>
        {
            rect.X = 10;
            rect.Y = 10;
            rect.Width = 200;
            rect.Height = 100;
            rect.Fill = "orange";
            rect.Filter = $"url(#{filterId})";
        });

        // 6. Save the SVG.
        svgDoc.Save("filter_example.svg");
        Console.WriteLine("SVG with filter saved.");
    }
}
