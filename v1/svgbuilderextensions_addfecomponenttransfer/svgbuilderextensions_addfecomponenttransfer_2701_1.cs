using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;          // for ComponentTransferType

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Add the root <svg> element
        doc.RootElement.AddSvg(svg =>
        {
            // Add a <filter> element (the builder for <filter> is also an ISVGElementBuilder)
            svg.AddFilter(filter =>
            {
                filter.Id("myTransfer");          // give the filter an id

                // Add the <feComponentTransfer> primitive
                filter.AddFeComponentTransfer(comp =>
                {
                    // <feFuncR> – linear gain with an intercept
                    comp.AddFuncR(r => r
                        .Type(ComponentTransferType.Linear)   // sets type attribute
                        .Intercept(0.2));                     // sets intercept attribute

                    // <feFuncG> – gamma correction (slope = 1, exponent = 2)
                    comp.AddFuncG(g => g
                        .Type(ComponentTransferType.Gamma)
                        .Slope(1)
                        .Exponent(2));

                    // <feFuncB> – simple linear transfer
                    comp.AddFuncB(b => b
                        .Type(ComponentTransferType.Linear)
                        .Intercept(0.1));
                });
            });

            // Use the filter on a rectangle so we can see the effect
            svg.AddRect(rect => rect
                .X(10).Y(10).Width(180).Height(180)
                .Fill("steelblue")
                .Filter("url(#myTransfer)"));
        });

        // Save the SVG (optional – just to verify the output)
        doc.Save("ComponentTransferExample.svg");
    }
}
