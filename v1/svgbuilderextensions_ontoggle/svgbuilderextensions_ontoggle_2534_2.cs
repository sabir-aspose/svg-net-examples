using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Builder;         // builder extensions (OnToggle, etc.)

class Program
{
    static void Main()
    {
        // 1. Create a new, empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add the 'ontoggle' attribute to the root <svg> element.
        //    The supplied script will be executed whenever the element is toggled.
        svgDoc.RootElement()
               .OnToggle("console.log('SVG element toggled');");

        // 3. Save the result – the generated file contains the ontoggle attribute.
        svgDoc.Save("toggle_example.svg");
    }
}
