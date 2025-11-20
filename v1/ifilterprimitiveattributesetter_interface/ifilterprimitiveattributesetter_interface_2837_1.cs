using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <filter> element.
        var filterBuilder = new FilterElementBuilder()
                                .SetId("myFilter")
                                .SetX(0)          // rectangle attributes come from IRectAttributeSetter
                                .SetY(0)
                                .SetWidth(200)
                                .SetHeight(200);

        // 3. Add a Gaussian blur primitive (<feGaussianBlur>) to the filter.
        var blurBuilder = new GaussianBlurElementBuilder()
                              .SetStdDeviation(5);

        // 4. Attach the primitive to the filter.
        filterBuilder.AddPrimitive(blurBuilder);

        // 5. Append the filter to the SVG document.
        svgDoc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Obtain the attribute‑setter interface for the primitive.
        IFilterPrimitiveAttributeSetter attrSetter = blurBuilder;

        // 7. Query some attributes.
        Console.WriteLine($"Has 'stdDeviation' attribute? {attrSetter.HasAttribute("stdDeviation")}");
        Console.WriteLine($"Has 'x' attribute (inherited rect)? {attrSetter.HasAttribute("x")}");
        Console.WriteLine($"Has any attributes? {attrSetter.HasAttributes()}");

        // 8. (Optional) Save the SVG to verify the output.
        svgDoc.Save("filter_example.svg");
    }
}
