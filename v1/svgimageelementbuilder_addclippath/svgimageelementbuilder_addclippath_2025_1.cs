using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <image> element.
        var imageBuilder = new SVGImageElementBuilder()
            // set the image source (href) and its geometry
            .SetHref("https://example.com/picture.png")
            .SetX(0).SetY(0).SetWidth(300).SetHeight(200)

            // 3. Add a clip‑path to the image.
            .AddClipPath(clip =>
            {
                // give the clipPath an id (optional but useful)
                clip.SetId("myClip");

                // define the clipping shape – a simple rectangle here
                // (SVGClipPathElementBuilder inherits shape‑building extensions,
                // so we can add a rectangle directly)
                clip.AddRect(rect =>
                {
                    rect.SetX(0).SetY(0).SetWidth(150).SetHeight(200);
                });
            });

        // 4. Insert the built image into the root <svg> element.
        svgDoc.Root.Add(imageBuilder);

        // 5. Save the SVG file.
        svgDoc.Save("clipped-image.svg");
    }
}
