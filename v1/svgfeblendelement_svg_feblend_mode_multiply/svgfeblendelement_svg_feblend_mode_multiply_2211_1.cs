using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class BlendMultiplyDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> section that will hold the filter definition
        var defs = doc.RootElement.AppendChild<SVGDefsElement>();

        // 3. Create a filter element
        var filter = defs.AppendChild<SVGFilterElement>();
        filter.SetAttribute("id", "multiplyFilter");

        // 4. Build an <feBlend> primitive with the *multiply* mode
        //    The constant SVG_FEBLEND_MODE_MULTIPLY corresponds to the string "multiply".
        var blend = filter.AppendChild<SVGFEBlendElementBuilder>()
                         .In2("SourceGraphic")                         // second input
                         .Mode(BlendMode.Multiply)                     // <-- use the multiply mode
                         .Result("blended")                            // name of the output
                         .Build();                                      // creates the <feBlend> node

        // 5. Use the filter on a simple rectangle
        var rect = doc.RootElement.AppendChild<SVGRectElement>();
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#multiplyFilter)");

        // 6. Save the SVG
        doc.Save("MultiplyBlend.svg");
    }
}
