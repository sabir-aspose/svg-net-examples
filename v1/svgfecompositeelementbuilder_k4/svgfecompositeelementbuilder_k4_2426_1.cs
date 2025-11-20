using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for the <feComposite> element
        SVGFECompositeElementBuilder feComposite = new SVGFECompositeElementBuilder()
            // Set the k4 attribute – the value is a double
            .K4(0.75);

        // The builder can now be added to an SVG document or filter definition.
        // (Adding it to a document is outside the scope of the documented API
        //  shown here, but the builder instance is ready for use.)
    }
}
