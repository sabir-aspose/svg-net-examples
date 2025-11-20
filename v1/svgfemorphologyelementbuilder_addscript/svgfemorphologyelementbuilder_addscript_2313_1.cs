using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svg = new SVGDocumentBuilder()
            .AddFilter(filter => filter
                // Add an feMorphology primitive
                .AddMorphology(morph => morph
                    .Operator(MorphologyOperator.Dilate)   // set operator
                    .Radius(2, 2)                         // set radius
                    // Attach a script to the feMorphology element
                    .AddScript(script => script
                        .Type("text/javascript")          // MIME type
                        .Href("https://example.com/morph.js") // external script
                    )
                )
            )
            .Build();   // builds the SVGDocument

        // Save the SVG to a file (or stream)
        svg.Save("morphology-with-script.svg");
    }
}
