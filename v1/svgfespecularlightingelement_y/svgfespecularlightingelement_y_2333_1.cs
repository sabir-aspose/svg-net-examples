using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the <defs> section
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = (SVGFilterElement)defs.AppendChild(doc.CreateElement("filter"));
        filter.Id = "specularFilter";

        // 3. Create the <feSpecularLighting> primitive
        var specular = (SVGFESpecularLightingElement)filter.AppendChild(
                          doc.CreateElement("feSpecularLighting"));
        specular.SpecularConstant.BaseVal = 1.0;   // just a sample setting
        specular.SpecularExponent.BaseVal = 20.0; // just a sample setting

        // 4. Read the current Y coordinate (default is 0)
        SVGAnimatedLength yAnim = specular.Y;
        Console.WriteLine($"Initial Y = {yAnim.BaseVal.Value}{yAnim.BaseVal.Unit}");

        // 5. Change the Y coordinate to 30 user‑space units
        yAnim.BaseVal = new SVGLength(30, SVGLengthUnit.UserSpaceOnUse);
        Console.WriteLine($"Updated Y = {yAnim.BaseVal.Value}{yAnim.BaseVal.Unit}");

        // 6. (Optional) Save the SVG to see the result
        doc.Save("specular.svg");
    }
}
