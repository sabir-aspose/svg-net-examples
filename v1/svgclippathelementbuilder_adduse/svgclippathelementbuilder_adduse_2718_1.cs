using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SvgDocument();

        // -------------------------------------------------
        // 1. Define a rectangle that will be referenced later
        // -------------------------------------------------
        svg.Root.AddDefs(defs =>
        {
            // <rect id="myRect" x="10" y="10" width="80" height="80"/>
            defs.AddRect(10, 10, 80, 80, rect => { });
        });

        // -------------------------------------------------
        // 2. Build a <clipPath> that contains a <use> element
        // -------------------------------------------------
        svg.Root.AddClipPath(clip =>
        {
            // <use href="#myRect"/>
            clip.AddUse(use =>
            {
                // The SVGUseElementBuilder exposes attribute setters.
                // Here we set the href attribute to reference the rectangle.
                use.SetHref("#myRect");
            });
        });

        // -------------------------------------------------
        // 3. Apply the clipping path to a visible shape
        // -------------------------------------------------
        svg.Root.AddRect(0, 0, 100, 100, rect =>
        {
            // clip-path="url(#clipPathId)" – the builder creates an id automatically.
            rect.SetClipPath("url(#clipPath)");
        });

        // Save the SVG (optional)
        svg.Save("clipPathWithUse.svg");
    }
}
