using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svgDoc = new SVGDocument();

        // Build the <defs> section and place a <clipPath> that contains a <text> element
        svgDoc.Root
            .AddDefs(defs => defs
                .AddClipPath(cp => cp
                    // <-- AddText is used here
                    .AddText(txt => txt
                        // Add the actual string that will be used as the clipping shape
                        .AddContent("Clip Text")
                    )
                )
            )
            // Use the clipPath on a rectangle so we can see the effect
            .AddRect(rect => rect
                .SetX(0)               // position of the rectangle
                .SetY(0)
                .SetWidth(200)
                .SetHeight(100)
                .SetFill("orange")
                // reference the clipPath defined above (id is auto‑generated)
                .SetClipPath("url(#" + cp.GetId() + ")")
            );

        // Save the SVG file
        svgDoc.Save("ClipPathWithText.svg");
    }
}
