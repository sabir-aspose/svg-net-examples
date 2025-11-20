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

        // 2. Build a <feDistantLight> element with elevation = 45° and azimuth = 60°.
        var distantLight = new SVGFEDistantLightElementBuilder()
                               .Elevation(45)   // elevation angle in degrees
                               .Azimuth(60)     // azimuth angle in degrees
                               .Build();        // creates the SVGFEDistantLightElement

        // 3. Create a <feDiffuseLighting> filter and attach the distant light.
        var diffuse = new SVGFEDiffuseLightingElement(doc);
        diffuse.AppendChild(distantLight);

        // 4. Put the filter into a <filter> element and add it to the document.
        var filter = new SVGFilterElement(doc);
        filter.Id = "myFilter";
        filter.AppendChild(diffuse);
        doc.RootElement.AppendChild(filter);

        // 5. Draw a rectangle and apply the filter.
        var rect = new SVGRectElement(doc);
        rect.X.BaseVal = 20;
        rect.Y.BaseVal = 20;
        rect.Width.BaseVal = 200;
        rect.Height.BaseVal = 100;
        rect.Fill.BaseVal = new SVGPaint("orange");
        rect.Filter.BaseVal = new SVGPaint("url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. (Optional) Read back the elevation value.
        double currentElevation = distantLight.Elevation.BaseVal;
        Console.WriteLine($"Elevation set to: {currentElevation}°");

        // 7. Save the SVG.
        doc.Save("DistantLightExample.svg");
    }
}
