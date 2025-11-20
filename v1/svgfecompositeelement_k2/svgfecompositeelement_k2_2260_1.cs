using System;
using Aspose.Svg;
using Aspose.Svg.Builder;      // builder classes
using Aspose.Svg.Filters;     // SVGFECompositeElement, SVGAnimatedNumber

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build an <feComposite> element with the arithmetic operator.
        //    The builder lets us set the k‑attributes fluently.
        var feCompositeBuilder = new SVGFECompositeElementBuilder()
                                    .Operator(SVGFECompositeOperator.Arithmetic) // operator enum is part of the API
                                    .K1(0.2)   // first coefficient
                                    .K2(0.5)   // <-- set the k2 attribute (the value we are interested in)
                                    .K3(0.0)
                                    .K4(0.0);

        // 3. Create the element from the builder and add it to a <filter>.
        SVGFECompositeElement feComposite = feCompositeBuilder.Build();   // Build() returns the element
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(feComposite);
        doc.RootElement.AppendChild(filter);

        // 4. Access the K2 value after the element has been created.
        SVGAnimatedNumber k2Animated = feComposite.K2;   // property from the context
        double k2Value = k2Animated.BaseVal;            // the actual numeric value

        Console.WriteLine($"k2 attribute value = {k2Value}");
    }
}
