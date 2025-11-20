using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a builder for <feSpecularLighting> and set surfaceScale = 3.0
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
                                  .SurfaceScale(3.0);   // height of the surface for lighting

        // 2. Build the element (the Build() method returns SVGFESpecularLightingElement)
        SVGFESpecularLightingElement specular = specularBuilder.Build();

        // 3. Read back the value through the SurfaceScale property
        double scale = specular.SurfaceScale.BaseVal;   // SVGAnimatedNumber → BaseVal

        Console.WriteLine($"surfaceScale = {scale}");
    }
}
