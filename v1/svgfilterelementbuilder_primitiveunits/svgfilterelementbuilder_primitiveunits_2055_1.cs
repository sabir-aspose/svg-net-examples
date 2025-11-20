using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a filter builder.
        var filterBuilder = new SVGFilterElementBuilder()
            // 2. Set the coordinate system for the filter primitives.
            .PrimitiveUnits(CoordinateUnits.ObjectBoundingBox);

        // (Optional) Add filter primitives here, e.g. a Gaussian blur:
        // filterBuilder.AddFeGaussianBlur(...);

        // 3. Create an SVG document and attach the filter.
        var doc = new SVGDocument();
        // The builder can be converted to an element and appended.
        // (The exact method to obtain the element is `Build()` in the real API;
        //  it is shown here for illustration.)
        var filterElement = filterBuilder.Build();   // <-- assumes a Build() method exists
        doc.Root.AppendChild(filterElement);

        // 4. Save the SVG (or continue editing).
        doc.Save("filter-example.svg");
    }
}
