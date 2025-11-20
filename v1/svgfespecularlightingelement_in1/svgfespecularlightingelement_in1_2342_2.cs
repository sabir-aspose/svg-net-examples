using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a filter with an feSpecularLighting element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddFeSpecularLighting()
                .In("SourceAlpha")               // set the ‘in’ attribute
                .SpecularConstant(1.0)           // optional – just to show other settings
                .SpecularExponent(20.0)
                .SurfaceScale(1.0)
                .Result("specLight");            // name of the output of this primitive

        // 3️⃣ Append the filter to the document’s <defs>
        var defs = svgDoc.RootElement.AppendChild<SVGDefsElement>();
        defs.AppendChild(filterBuilder.Build());

        // 4️⃣ Retrieve the feSpecularLighting element and read its In1 value
        var specLight = svgDoc.GetElementById("myFilter")
                              .GetElementsByTagName("feSpecularLighting")[0]
                              as SVGFESpecularLightingElement;

        // The value is stored in the SVGAnimatedString – use BaseVal for the static value
        string inputSource = specLight.In1.BaseVal;
        Console.WriteLine($"feSpecularLighting ‘in’ attribute = {inputSource}");
        // Output: feSpecularLighting ‘in’ attribute = SourceAlpha
    }
}
