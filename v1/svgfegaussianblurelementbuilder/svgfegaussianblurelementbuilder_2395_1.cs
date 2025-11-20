using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a filter that contains a Gaussian blur primitive.
        var filter = new SVGFilterElementBuilder()
            .AddFeGaussianBlur(blur =>               // extension method adds <feGaussianBlur>
                blur.StdDeviation(4, 2)               // set stdDeviation="4 2"
                     .Attribute("result", "blurred")) // optional extra attribute
            .Build(doc);                               // creates the <filter> element

        // 3. Add a rectangle that will use the filter.
        new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "180")
            .Attribute("height", "100")
            .Attribute("fill", "steelblue")
            .Attribute("filter", $"url(#{filter.Id})") // apply the filter
            .Build(doc);

        // 4. Save the SVG.
        doc.Save("feGaussianBlur_example.svg");
    }
}
