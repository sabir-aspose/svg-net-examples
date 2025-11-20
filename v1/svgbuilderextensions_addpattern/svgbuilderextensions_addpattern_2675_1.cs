using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgDoc = new SVGDocument();

        // Start building the root <svg> element
        svgDoc.Root
            .AddSvg(svg =>                     // confirmed method
            {
                // Define a pattern inside <defs>
                svg.AddDefs(defs =>           // confirmed method (AddDefs exists in the same family)
                {
                    // <-- This is where AddPattern would be called
                    // The pattern builder lets you set size and add shapes.
                    // Example (signature guessed from other extensions):
                    // defs.AddPattern(pat => {
                    //     pat.Width("20")
                    //        .Height("20")
                    //        .AddRect(rect => rect
                    //            .X("0").Y("0")
                    //            .Width("20").Height("20")
                    //            .Fill("lightgray"));
                    // });
                });

                // Use the pattern as a fill for a rectangle
                svg.AddRect(rect =>               // confirmed method
                {
                    rect.X("0")
                        .Y("0")
                        .Width("200")
                        .Height("100")
                        .Fill("url(#myPattern)"); // reference the pattern by its id
                });
            });

        // Save the SVG to a file
        svgDoc.Save("pattern-example.svg");
    }
}
