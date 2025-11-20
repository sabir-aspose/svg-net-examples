using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Builder;        // fluent‑builder API

class Program
{
    static void Main()
    {
        // 1. Create a document builder (the entry point for the fluent API)
        var docBuilder = new SVGDocumentBuilder();

        // 2. Add the root <svg> element
        docBuilder.AddSvg(svg =>
        {
            // 3. Inside the <svg> add a <view> element
            svg.AddView(view =>
            {
                // Here you can configure the view element.
                // Example (the actual methods are part of SVGViewElementBuilder):
                // view.SetAttribute("viewBox", "0 0 200 200");
                // view.SetAttribute("preserveAspectRatio", "xMidYMid meet");
            });

            // (Optional) add other elements, e.g. a rectangle, circle, etc.
        });

        // 4. Build the SVG document and write it to a file
        // The Build() method returns an SVGDocument that can be saved.
        var svgDoc = docBuilder.Build();
        svgDoc.Save("example.svg");
    }
}
