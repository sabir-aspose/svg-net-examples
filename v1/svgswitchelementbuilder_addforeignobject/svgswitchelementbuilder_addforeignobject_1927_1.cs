using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Start building the root <svg> element.
        var svgBuilder = new SVGElementBuilder<SVGDocument>(doc);

        // 3. Add a <switch> element and, inside it, a <foreignObject>.
        svgBuilder.AddSwitch(switchBuilder =>
        {
            // The lambda receives an SVGSwitchElementBuilder.
            // Here we add a foreignObject to the switch.
            switchBuilder.AddForeignObject(fobjBuilder =>
            {
                // ---- configuration of the foreignObject ----
                // (Only the method call is required; any attribute
                //  setters that exist on SVGForeignObjectElementBuilder
                //  can be used here, e.g. SetAttribute, SetInnerHtml, …)
                // Example (if SetAttribute is available):
                // fobjBuilder.SetAttribute("x", "20");
                // fobjBuilder.SetAttribute("y", "30");
                // fobjBuilder.SetAttribute("width", "150");
                // fobjBuilder.SetAttribute("height", "80");
                // ------------------------------------------------
            });
        });

        // 4. Save the generated SVG.
        doc.Save("switch-with-foreignObject.svg");
    }
}
