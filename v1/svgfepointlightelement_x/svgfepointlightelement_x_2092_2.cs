using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains <fePointLight>
        var doc = new SVGDocument("pointlight.svg");

        // 2. Locate the <fePointLight> element (first one in the document)
        var pointLight = doc.GetElementsByTagName("fePointLight")[0] as SVGFEPointLightElement;
        if (pointLight == null)
        {
            Console.WriteLine("No <fePointLight> element found.");
            return;
        }

        // 3. Read the current X coordinate
        double currentX = pointLight.X.BaseVal.Value;
        Console.WriteLine($"Current X coordinate of the point light: {currentX}");

        // 4. Change the X coordinate (move the light 50 units to the right)
        pointLight.X.BaseVal.Value = currentX + 50;

        // 5. Save the modified SVG
        doc.Save("pointlight_modified.svg");
        Console.WriteLine("Modified SVG saved as pointlight_modified.svg");
    }
}
