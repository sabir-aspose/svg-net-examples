using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <switch> element.
        var switchElement = new SVGSwitchElementBuilder()
            // First alternative – a clickable link (<a>).
            .AddA(a =>
            {
                a.Href = "https://example.com";
                a.AddText(t => t.Content = "Visit example.com");
            })
            // Second alternative – a simple graphic group (<g>) with a rectangle.
            .AddG(g =>
            {
                g.AddRect(r =>
                {
                    r.X = 10; r.Y = 10;
                    r.Width = 80; r.Height = 40;
                    r.Fill = "lightblue";
                });
            })
            .Build();                     // Build returns the SVGSwitchElement.

        // 3. Append the <switch> to the root <svg> element.
        doc.RootElement.AppendChild(switchElement);

        // 4. Save the SVG file.
        doc.Save("switch_example.svg");
    }
}
