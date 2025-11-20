using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for the <feBlend> element.
        var blendBuilder = new SVGFEBlendElementBuilder()
            // First input – the graphic that is being filtered.
            .In1("SourceGraphic")
            // Second input – the graphic that will be blended with the first.
            .In2("BackgroundImage");   // <-- sets the ‘in2’ attribute

        // 2. Build the actual SVGFEBlendElement instance.
        SVGFEBlendElement blendElement = blendBuilder.Build();

        // 3. Read the value of the ‘in2’ attribute via the In2 property.
        //    The property returns an SVGAnimatedString.
        SVGAnimatedString in2Value = blendElement.In2;

        // 4. Output the identifier that was stored in ‘in2’.
        //    (BaseVal holds the actual string value.)
        System.Console.WriteLine($"feBlend.in2 = {in2Value.BaseVal}");
    }
}
