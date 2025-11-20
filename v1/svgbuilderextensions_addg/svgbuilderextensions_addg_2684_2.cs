using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build the SVG markup
        doc.RootElement
           .AddSvg(svg =>                     // <svg …>
           {
               svg.Width("200")
                  .Height("200")
                  .AddG(g =>                 // <g id="myGroup">
                  {
                      g.Id("myGroup")
                       .AddRect(rect =>       //   <rect …/>
                       {
                           rect.X("20")
                               .Y("20")
                               .Width("160")
                               .Height("160")
                               .Fill("lightblue");
                       });
                  });
           });

        // Save the result
        doc.Save("grouped.svg", new SVGSaveOptions());
    }
}
