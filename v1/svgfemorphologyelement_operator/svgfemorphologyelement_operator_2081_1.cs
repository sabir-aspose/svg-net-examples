using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element that will contain the morphology primitive.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feMorphology> element.
        var morphologyBuilder = new SVGFEMorphologyElementBuilder()
                                    .Operator(MorphologyOperator.Dilate);   // ← set operator

        // (optional) you could also set the radius here if a builder method exists,
        // otherwise you can set it directly on the built element later.

        // 4. Create the actual element and add it to the filter.
        SVGFEMorphologyElement morphology = morphologyBuilder.Build();
        filter.AppendChild(morphology);

        // 5. Read back the operator value (for demonstration).
        SVGAnimatedEnumeration opEnum = morphology.Operator;
        // The enumeration’s base value is the string "dilate" or "erode".
        string opValue = opEnum.BaseVal;   // "dilate" in this case

        System.Console.WriteLine($"Morphology operator = {opValue}");

        // 6. (optional) Save the SVG to a file to see the generated markup.
        doc.Save("morphology_example.svg");
    }
}
