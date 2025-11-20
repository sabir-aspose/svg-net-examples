using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Create a <filter> element
        var filter = new SvgFilterElement(doc);
        filter.Id = "myFilter";

        // 3. Create the <feDiffuseLighting> primitive
        var diffuse = new SVGFEDiffuseLightingElement(doc);

        // 4. Set required attributes (using the builder for convenience)
        new SVGFEDiffuseLightingElementBuilder()
                .DiffuseConstant(1.0)      // diffuseConstant attribute
                .SurfaceScale(1.0)         // surfaceScale attribute
                .Build(diffuse);           // apply the builder settings to the element

        // 5. Set the 'result' attribute via the Result property
        diffuse.Result.BaseVal = "diffuseOut";

        // 6. Add the primitive to the filter and the filter to the document
        filter.AppendChild(diffuse);
        doc.RootElement.AppendChild(filter);

        // 7. Read the value back – this is what other filter primitives would use
        string resultName = diffuse.Result.BaseVal;
        Console.WriteLine($"The result name of the diffuse lighting primitive is: {resultName}");

        // (Optional) Save the SVG to see the generated markup
        doc.Save("output.svg");
    }
}
