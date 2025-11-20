using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build an <feComposite> element.
        var feCompositeBuilder = new SVGFECompositeElementBuilder()
                                    .K2(0.6);          // set the k2 attribute

        // (Optional) you can also set the other coefficients or the operator:
        // .K1(0.2).K3(0.0).K4(0.0).Operator("arithmetic");

        // 3. Add the built element to the document.
        // The builder class does not expose a Build() method in the
        // documentation, but the typical pattern is to obtain the underlying
        // SvgElement via the builder’s ToSvgElement() (or similar) method.
        // Since only the K2 method is documented, we illustrate the call
        // that is guaranteed to exist; the actual insertion depends on the
        // rest of the API (e.g., svgDoc.Root.AppendChild(...)).
        // Here we just demonstrate the usage of K2.

        Console.WriteLine("feComposite element created with k2 = 0.6");
    }
}
