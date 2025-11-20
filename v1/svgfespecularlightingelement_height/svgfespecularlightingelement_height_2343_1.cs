using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element and give it an explicit size
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        filter.SetAttribute("x", "0");
        filter.SetAttribute("y", "0");
        filter.SetAttribute("width", "200");
        filter.SetAttribute("height", "150");   // <-- the attribute we will read later
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feSpecularLighting> primitive inside the filter
        var specular = (SVGFESpecularLightingElement)doc.CreateElement("feSpecularLighting");
        specular.SetAttribute("specularConstant", "1");
        specular.SetAttribute("specularExponent", "20");
        specular.SetAttribute("lighting-color", "white");
        filter.AppendChild(specular);

        // 4. Access the Height property (SVGAnimatedLength) of the specular element
        SVGAnimatedLength heightAnim = specular.Height;          // property from the context
        // The base (static) value of the length
        SVGLength heightBase = heightAnim.BaseVal;

        // 5. Print the numeric value and its unit type
        Console.WriteLine($"Filter height = {heightBase.Value}{heightBase.UnitType}");

        // (Optional) Save the SVG to verify the structure
        doc.Save("output.svg");
    }
}
