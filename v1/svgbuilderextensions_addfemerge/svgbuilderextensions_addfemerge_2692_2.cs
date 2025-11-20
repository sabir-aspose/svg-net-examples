using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        var doc = new SVGDocument();

        // Build the SVG content
        doc.RootElement
            .AddSvg(svg =>                     // <svg>
            {
                svg.Width(200).Height(200);

                // Define a filter that blurs the graphic and then merges
                // the blurred result with the original source graphic.
                svg.AddDefs(defs =>           // <defs>
                {
                    defs.AddFilter(filter => // <filter id="myFilter">
                    {
                        filter.Id("myFilter");

                        // 1️⃣ Gaussian blur primitive
                        filter.AddFeGaussianBlur(blur => 
                            blur.StdDeviation(4).Result("blurResult"));

                        // 2️⃣ Merge primitive – combines the blur with the source
                        filter.AddFeMerge(merge =>
                        {
                            // Set a name for the merged output (optional)
                            merge.Result("mergedResult");

                            // Add the required <feMergeNode> children.
                            // The builder for each node is obtained via AddFeMergeNode.
                            merge.AddFeMergeNode(node => node.In("blurResult"));
                            merge.AddFeMergeNode(node => node.In("SourceGraphic"));
                        });
                    });
                });

                // A rectangle that uses the filter defined above
                svg.AddRect(rect =>
                {
                    rect.X(20).Y(20).Width(160).Height(160)
                        .Fill("orange")
                        .Filter("url(#myFilter)");
                });
            });

        // Save the SVG file
        doc.Save("FeMergeExample.svg");
    }
}
