using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a linear gradient that references another gradient
        //    (the referenced gradient must exist elsewhere in the same document,
        //     e.g. inside a <defs> element with id="baseGrad").
        var gradientBuilder = new SVGLinearGradientElementBuilder()
                                   .Href("#baseGrad");   // <-- set the href attribute

        // 3. The builder now represents:
        //    <linearGradient href="#baseGrad" />
        //    You can add it to the document (e.g. to a <defs> element) with the
        //    normal SVG DOM methods – those steps are the same as for any other
        //    element and are not shown here because they are not part of the
        //    `Href` API itself.

        // Example of attaching the gradient to <defs> (illustrative only):
        // var defs = svgDoc.RootElement.AppendChild(new SVGDefsElementBuilder().Build(svgDoc));
        // defs.AppendChild(gradientBuilder.Build(svgDoc));

        // 4. Save the SVG (optional).
        // svgDoc.Save("gradient‑with‑href.svg");
    }
}
