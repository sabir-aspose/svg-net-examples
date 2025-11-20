using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for <feComposite>
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                   // 2. Choose the composite operator you need.
                                   //    Here we use the "over" operator (the most common one).
                                   .Operator(CompositeOperator.Over);

        // At this point the builder holds a <feComposite operator="over"> element.
        // You can now add it to a <filter> element or to any other SVG structure
        // that accepts filter primitives (the exact method to attach it is not
        // shown in the current documentation).

        // Example of obtaining the underlying DOM element (if needed):
        // var feCompositeElement = compositeBuilder.Build();   // Build() is the typical
        // method in Aspose.SVG builders, but its signature is not listed in the
        // provided context, so the call is omitted here.
    }
}
