using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2️⃣ Get the root‑element builder (the <svg> element).
        var rootBuilder = svgDoc.RootElementBuilder();

        // 3️⃣ Add a simple <circle> and immediately attach an <animateMotion> to it.
        rootBuilder
            .AddElement("circle", circle =>
            {
                // (Optional) set circle attributes here, e.g. cx, cy, r, fill.
                // The concrete attribute‑setting methods are part of the
                // circle builder and are not shown in this minimal snippet.
            })
            .AddAnimateMotion(am =>
            {
                // 4️⃣ Configure the <animateMotion> element.
                // The following calls are typical; they belong to
                // SVGAnimateMotionElementBuilder.
                am.SetAttribute("path", "M0,0 L150,0 L150,150 L0,150 Z"); // motion path
                am.SetAttribute("dur", "4s");                           // duration
                am.SetAttribute("repeatCount", "indefinite");           // loop forever
            });

        // 5️⃣ Save the resulting SVG file.
        svgDoc.Save("AnimatedCircle.svg");
    }
}
