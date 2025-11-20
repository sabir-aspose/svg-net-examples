using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a builder for <feComposite> and set the k4 coefficient.
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                   .K4(0.25);               // sets the ‘k4’ attribute

        // 2. Build the element (the Build() method is part of the builder API).
        SVGFECompositeElement composite = compositeBuilder.Build();

        // 3. The element can now be added to a filter (omitted – focus on K4).

        // 4. Read back the k4 value through the K4 property.
        SVGAnimatedNumber k4Animated = composite.K4;
        double k4Value = k4Animated.BaseVal;   // numeric value of the attribute

        Console.WriteLine($"k4 = {k4Value}");
    }
}
