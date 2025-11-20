using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the <defs> section
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = (SVGFilterElement)defs.AppendChild(doc.CreateElement("filter"));
        filter.SetAttribute("id", "myFilter");

        // 3. Add an <feSpecularLighting> primitive
        var specular = (SVGFESpecularLightingElement)filter.AppendChild(doc.CreateElement("feSpecularLighting"));
        specular.SetAttribute("surfaceScale", "1");
        specular.SetAttribute("specularConstant", "1");
        specular.SetAttribute("specularExponent", "20");
        specular.SetAttribute("lighting-color", "white");

        // 4. Give the primitive a result name – this is what the Result property exposes
        specular.SetAttribute("result", "specOut");

        // 5. Read back the result name via the Result property
        string resultName = specular.Result.BaseVal;   // "specOut"
        Console.WriteLine($"feSpecularLighting result name = {resultName}");

        // 6. (Optional) Use the filter on a shape
        var rect = (SVGRectElement)doc.RootElement.AppendChild(doc.CreateElement("rect"));
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#myFilter)");

        // 7. Save the SVG
        doc.Save("SpecularLightingResult.svg");
    }
}
