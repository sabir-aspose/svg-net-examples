using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class MorphologyResultDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>
        var defs = doc.RootElement.AppendChild<SVGDefsElement>();
        var filter = defs.AppendChild<SVGFilterElement>();
        filter.SetAttribute("id", "myFilter");

        // 3. Build an <feMorphology> primitive
        var morphologyBuilder = new SVGFEMorphologyElementBuilder()
                                    .Operator(MorphologyOperator.Dilate)   // set operator
                                    .Radius(2.0f);                         // set radius (builder method exists)

        // 4. Append the built element to the filter
        SVGFEMorphologyElement morphology = filter.AppendChild(morphologyBuilder.Build());

        // 5. Give the primitive a name that can be referenced later
        morphology.SetAttribute("result", "morphOut");

        // 6. Read the name back through the Result property
        string resultName = morphology.Result.AnimVal;   // AnimVal holds the current string value
        Console.WriteLine($"feMorphology result attribute = '{resultName}'");

        // (Optional) Save the SVG to see the generated markup
        doc.Save("MorphologyResult.svg");
    }
}
