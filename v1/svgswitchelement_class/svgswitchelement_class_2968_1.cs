using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <switch> element.
        var switchBuilder = new SVGSwitchElementBuilder()
            // Fallback: plain text that will be shown if no other child matches.
            .AddText(txt => txt
                .SetAttribute("x", "10")
                .SetAttribute("y", "30")
                .SetTextContent("Fallback text"))

            // Primary content: a group that contains a red rectangle.
            .AddG(g => g
                .AddRect(r => r
                    .SetAttribute("x", "0")
                    .SetAttribute("y", "0")
                    .SetAttribute("width", "120")
                    .SetAttribute("height", "60")
                    .SetAttribute("fill", "red")));

        // 3. Convert the builder into an actual SVGSwitchElement.
        SVGSwitchElement switchElem = switchBuilder.Build();

        // 4. Append the <switch> to the root <svg> element.
        doc.RootElement.AppendChild(switchElem);

        // 5. (Optional) Inspect the created element.
        System.Console.WriteLine($"Child count: {switchElem.ChildElementCount}");

        // 6. Save the SVG file.
        doc.Save("SwitchExample.svg");
    }
}
