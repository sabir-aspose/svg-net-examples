using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build the root <svg> element and declare the XLink namespace.
        var svgBuilder = new SVGSVGElementBuilder()
                            .WithXlink()                                   // adds xmlns:xlink
                            .AddA(a => a.XlinkHref("https://example.com")); // <a xlink:href="…">

        // 3. Build the element and attach it to the document.
        SVGElement svgRoot = svgBuilder.Build(doc);
        doc.Root.AppendChild(svgRoot);

        // 4. Save the result.
        doc.Save("output.svg");
    }
}
