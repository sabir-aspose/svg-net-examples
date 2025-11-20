using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the <svg> root and a <text> element inside it.
        // The <text> element gets a 'lang' attribute set to "en".
        doc.RootElement
            .AddSvg(svg =>                     // <svg …>
                svg.AddText(text =>            //   <text …>
                    text
                        .Content("Hello, world!") //   text content
                        .Lang("en")               //   lang="en"
                        .X(10)                    //   x="10"
                        .Y(30)                    //   y="30"
                )
            );

        // Save the resulting SVG file
        doc.Save("hello.svg");
    }
}
