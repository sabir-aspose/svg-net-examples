using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Builder;         // Builder‑fluent API

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element and attach an onselect handler.
        //    The builder returned by AddText implements
        //    ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore the OnSelect extension is available.
        var textBuilder = svgDoc.Root()
                               .AddText("Select this text")
                               .OnSelect("console.log('text was selected');");

        // 3. The builder creates the actual element when Build() is called.
        var textElement = textBuilder.Build();

        // 4. Add the element to the SVG document.
        svgDoc.Root().AppendChild(textElement);

        // 5. Save the SVG file – the generated <text> element now carries
        //    an onselect attribute.
        svgDoc.Save("output.svg");
    }
}
