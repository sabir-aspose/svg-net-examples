using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <switch> element.
        var switchBuilder = new SVGSwitchElementBuilder();

        // 3. Add a <text> child to the switch.
        switchBuilder.AddText(txt =>
        {
            // Set position and style of the text.
            txt.SetAttribute("x", "30")
               .SetAttribute("y", "60")
               .SetAttribute("font-size", "24")
               .SetAttribute("fill", "darkblue");

            // Define the actual text content.
            txt.SetContent("Aspose.SVG Switch");
        });

        // 4. Obtain the built <switch> element.
        // (All builder classes inherit from SVGElementBuilder, which provides Build())
        var switchElement = switchBuilder.Build();

        // 5. Append the <switch> to the root <svg> element.
        doc.RootElement.AppendChild(switchElement);

        // 6. Save the SVG file.
        doc.Save("SwitchWithText.svg");
    }
}
