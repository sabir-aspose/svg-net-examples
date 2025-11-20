using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces
using Aspose.Svg.Builder.Extensions; // brings FontKerning into scope

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svg = new SVG();

        // 2. Build a <text> element inside the root <svg>.
        //    The builder returned implements IAttributeSetter &
        //    IPresentationAttributeSetter, so FontKerning can be used.
        var textBuilder = svg.RootElement()
                             .AddText("Kerning demo")          // creates a TextBuilder
                             .FontKerning(1.5, LengthType.Em)   // ← our call
                             .FontSize(24)                       // another presentation attribute
                             .Fill("black");                     // core attribute

        // 3. Finalise the element (the builder pattern builds it automatically).

        // 4. Save the SVG to a file.
        svg.Save("KerningExample.svg");
    }
}
