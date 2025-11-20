using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <feDistantLight> element with an azimuth of 45°.
        var distantLightBuilder = new SVGFEDistantLightElementBuilder()
                                      .Azimuth(45.0);   // ← sets the azimuth attribute

        // 3. Create a <feDiffuseLighting> filter and add the distant‑light element.
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .AddChild(distantLightBuilder); // add the light source

        // 4. Build the complete <filter> element and attach it to the document.
        var filterBuilder = new SVGFilterElementBuilder()
                                .AddChild(diffuseBuilder);
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Retrieve the created <feDistantLight> element to read its azimuth.
        var distantLight = doc.RootElement
                               .GetElementsByTagName("feDistantLight")[0] as SVGFEDistantLightElement;

        if (distantLight != null)
        {
            // The Azimuth property returns an SVGAnimatedNumber.
            double azimuthDeg = distantLight.Azimuth.BaseVal.Value;
            Console.WriteLine($"Azimuth of the distant light = {azimuthDeg}°");
        }

        // (Optional) Save the SVG to a file.
        doc.Save("distant-light.svg");
    }
}
