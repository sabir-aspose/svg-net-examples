using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build an SVG document that contains:
        // <svg>
        //   <switch>
        //     <a href="https://example.com">
        //       <g></g>
        //     </a>
        //   </switch>
        // </svg>
        var svgDocument = new SVGBuilder()
            .AddSvg(svg =>                     // <svg>
            {
                svg.AddSwitch(sw =>           //   <switch>
                {
                    // Add an <a> element inside the <switch>
                    sw.AddA(a =>              //     <a>
                    {
                        // Example of setting an attribute (href) – the
                        // generic attribute setter is available on the builder.
                        a.SetAttribute("href", "https://example.com");

                        // Add a <g> element as a child of the <a>
                        a.AddG(g => { /* you could add more children here */ });
                    });
                });
            })
            .Build();                         // creates the SVGDocument instance

        // Save the generated SVG (optional)
        svgDocument.Save("switch-with-a.svg");
    }
}
