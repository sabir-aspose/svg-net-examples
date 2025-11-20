using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Add a <feDiffuseLighting> primitive and set its diffuseConstant.
        //    The builder extension lets us configure the element fluently.
        filter.AddFeDiffuseLighting(b => b
            .DiffuseConstant(2.5)   // <-- sets the diffuseConstant attribute
            .SurfaceScale(1.0));    // required attribute for the primitive

        // 4. Retrieve the created <feDiffuseLighting> element.
        var feDiffuse = (SVGFEDiffuseLightingElement)filter.FirstChild;

        // 5. Read the diffuseConstant value via the DiffuseConstant property.
        //    The property returns an SVGAnimatedNumber; its BaseVal holds the numeric value.
        double constant = feDiffuse.DiffuseConstant.BaseVal;
        Console.WriteLine($"diffuseConstant = {constant}");

        // (Optional) Save the SVG to see the generated markup.
        doc.Save("DiffuseLighting.svg");
    }
}
