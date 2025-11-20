using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an SVG document and add a <svg> root element
        var svgDoc = new SvgDocumentBuilder()
            .AddSvg(root =>
            {
                // Add a <text> element inside the <svg>
                root.AddText(txt =>
                {
                    txt
                        .Content("مرحبا")          // Arabic word “Hello”
                        .X(20)                     // X‑position
                        .Y(40)                     // Y‑position
                        .Direction(TextDirection.Rtl); // ← set the direction attribute
                });
            })
            .Build();   // Build() returns an SvgDocument (method is part of the builder API)

        // Save the generated SVG
        svgDoc.Save("direction-example.svg");
    }
}
