using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the lighting primitive
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.Id = "specularFilter";

        // 3. Create the <feSpecularLighting> element
        var specular = doc.CreateElement("feSpecularLighting") as SVGFESpecularLightingElement;

        // (optional) set other attributes – here we just leave defaults
        // specular.SurfaceScale = 2.0;   // example of another property

        // 4. Assemble the filter
        filter.AppendChild(specular);
        doc.RootElement.AppendChild(filter);

        // 5. Read the Width attribute via the Width property
        SVGAnimatedLength widthAnim = specular.Width;   // ← the property we are interested in

        // The animated length contains a base (static) value.
        // We can output it directly; ToString() gives a readable representation.
        Console.WriteLine($"feSpecularLighting width = {widthAnim}");
    }
}
