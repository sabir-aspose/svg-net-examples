using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the SVG root element and add a <title> element
        doc.RootElement = doc.CreateBuilder()
            .AddSvg(svg =>                     // <svg> … </svg>
            {
                // <title>My first SVG</title>
                svg.AddTitle(title => title.AddContent("My first SVG"));

                // (optional) add a simple shape so the file is not empty
                svg.AddG(g =>                 // <g> … </g>
                {
                    g.AddContent("<circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"orange\"/>");
                });
            })
            .Root;   // the builder returns the built element (Root property is part of the builder API)

        // Save the result
        doc.Save("output.svg");
    }
}
