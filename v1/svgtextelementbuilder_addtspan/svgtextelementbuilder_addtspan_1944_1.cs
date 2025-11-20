using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element with two nested <tspan> elements
        var textBuilder = new SVGTextElementBuilder()
            .AddTSpan(tspan =>                     // first <tspan>
            {
                // set the displayed text
                tspan.AddText("Hello ");
                // style the first part (red)
                tspan.AddStyle(style => style.Fill = "red");
            })
            .AddTSpan(tspan =>                     // second <tspan>
            {
                tspan.AddText("World");
                tspan.AddStyle(style => style.Fill = "blue");
            });

        // 3. Append the built <text> element to the SVG root
        svgDoc.Root.AddChild(textBuilder);

        // 4. Save the SVG (optional – just to see the result)
        svgDoc.Save("output.svg");
    }
}
