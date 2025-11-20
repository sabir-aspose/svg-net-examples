using System;
using System.Reflection;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new Document();

        // Build a diffuse‑lighting filter primitive
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.0)   // example value
                                 .SurfaceScale(1.0);    // example value

        // Create the filter element and add it to the document
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(diffuseBuilder.BuildElement(doc));
        doc.RootElement.AppendChild(filter);

        // Use reflection to list all public properties of SVGFEDiffuseLightingElement
        var diffuseElem = (SVGFEDiffuseLightingElement)filter.FirstChild;
        Console.WriteLine("Properties of SVGFEDiffuseLightingElement:");
        foreach (PropertyInfo pi in diffuseElem.GetType().GetProperties())
        {
            Console.WriteLine($"- {pi.Name} ({pi.PropertyType.Name})");
        }
    }
}
