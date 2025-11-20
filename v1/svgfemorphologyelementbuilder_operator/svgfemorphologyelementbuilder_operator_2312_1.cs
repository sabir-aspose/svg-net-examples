using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Create a <filter> element that will hold the primitive
        var filter = new SVGFilterElementBuilder()
                        .Id("morphFilter")          // give the filter an id
                        .Build(svgDoc);              // attach it to the document

        // 3. Build the <feMorphology> primitive
        var morphology = new SVGFEMorphologyElementBuilder()
                            .Operator(MorphologyOperator.Dilate)   // ← set operator
                            .Radius(3)                             // radius of the operation
                            .In("SourceGraphic")                   // input image
                            .Build(filter);                        // add to the filter

        // 4. Apply the filter to a simple rectangle so we can see the effect
        var rect = new SVGRectElementBuilder()
                       .X(20).Y(20).Width(100).Height(100)
                       .Fill("steelblue")
                       .Filter("url(#morphFilter)")   // reference the filter
                       .Build(svgDoc);

        // 5. Save the SVG file
        svgDoc.Save("MorphologyExample.svg");
    }
}
