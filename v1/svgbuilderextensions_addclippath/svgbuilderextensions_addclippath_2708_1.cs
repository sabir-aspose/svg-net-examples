using Aspose.Svg;
using Aspose.Svg.Builder;

class ClipPathDemo
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the SVG content
        doc.RootElement
            // 1️⃣ Define a clipPath inside a <defs> block
            .AddDefs(defs => defs.AddClipPath(clip =>
            {
                // Give the clipPath an id so it can be referenced later
                clip.Id("myClip");

                // Define the clipping shape – a simple rectangle (0,0)-(80,80)
                clip.AddPath(p => p.MoveTo(0, 0)
                                   .LineTo(80, 0)
                                   .LineTo(80, 80)
                                   .LineTo(0, 80)
                                   .ClosePath());
            }))

            // 2️⃣ Add a visible shape (a larger blue rectangle)
            .AddPath(p => p.MoveTo(0, 0)
                           .LineTo(120, 0)
                           .LineTo(120, 120)
                           .LineTo(0, 120)
                           .ClosePath(),
                     fill: "blue")

            // 3️⃣ Apply the previously defined clipPath to the shape
            .ClipPath(cp => cp.Url("#myClip"));

        // Save the result (optional)
        doc.Save("ClipPathExample.svg");
    }
}
