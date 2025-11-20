using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svg = new SVGDocument();

        // 2. Add a <filter> element with id="myFilter".
        var filter = svg.Root.AddFilter("myFilter");

        // 3. Inside the filter add an <feComposite> primitive.
        //    The lambda receives an SVGFECompositeElementBuilder that we can configure.
        filter.AddFeComposite(comp =>
        {
            // 4. Choose the compositing rule – here we use "Over".
            //    The builder exposes a property (or method) that accepts CompositeOperator.
            //    The exact member name is `Operator` in the current API.
            comp.Operator = CompositeOperator.Over;
        });

        // 5. (Optional) Save the SVG to verify the output.
        svg.Save("output.svg");
    }
}
