using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build an <feComposite> element and set its k1 attribute.
        //    The method returns the builder, so we can chain calls if needed.
        var feCompositeBuilder = new SVGFECompositeElementBuilder()
                                     .K1(0.6);   // sets k1="0.6"

        // 3. (Optional) You could continue configuring the element:
        //    .K2(0.2).K3(0.0).K4(1.0) – all of these methods exist in the same builder.

        // 4. The built element can now be added to a <filter> definition
        //    and referenced from graphic elements (code omitted because only
        //    the K1 method is guaranteed by the documentation).
    }
}
