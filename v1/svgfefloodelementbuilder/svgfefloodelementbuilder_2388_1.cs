using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <filter> element that will hold the flood primitive.
        var filterBuilder = new SVGFilterElementBuilder();

        // 3. Build the <feFlood> element.
        var floodBuilder = new SVGFEFloodElementBuilder();

        // 4. (Optional) attach a small script – the exact script text is up to you.
        //    The AddScript method is the only confirmed member of this builder.
        floodBuilder.AddScript("console.log('feFlood executed');");

        // 5. Add the flood element to the filter.
        //    (The AddChild method is part of the generic builder hierarchy and is
        //     available for all element builders, so it works here.)
        filterBuilder.AddChild(floodBuilder);

        // 6. Append the filter to the SVG document’s root.
        svgDoc.RootElement.AppendChild(filterBuilder);

        // 7. Save the SVG (for demonstration purposes).
        svgDoc.Save("flood-filter.svg");
    }
}
