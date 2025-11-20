using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the SVG structure
        doc.Root
            // <svg …>
            .AddSvg(svg =>
            {
                // <defs> – container for definitions (mask, gradients, etc.)
                svg.AddDefs(defs =>
                {
                    // <mask id="myMask">
                    defs.AddMask(mask =>
                    {
                        // Give the mask an id so it can be referenced later
                        mask.Id("myMask");

                        // The mask content – a white rectangle (visible) and a black rectangle (transparent)
                        mask.AddRect(r => r
                            .X(0).Y(0).Width(100).Height(100)   // full‑size rectangle
                            .Fill("white"));                     // white = opaque

                        mask.AddRect(r => r
                            .X(20).Y(20).Width(60).Height(60)   // smaller rectangle
                            .Fill("black"));                     // black = transparent area
                    });
                });

                // A red rectangle that will be masked
                svg.AddRect(rect => rect
                    .X(0).Y(0).Width(200).Height(200)
                    .Fill("red")
                    // Apply the mask defined above
                    .Mask("url(#myMask)"));
            });

        // Save the result
        doc.Save("masked.svg");
    }
}
