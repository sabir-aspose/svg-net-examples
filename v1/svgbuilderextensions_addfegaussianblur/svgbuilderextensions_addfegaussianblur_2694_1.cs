using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build the SVG content
        doc.RootElement.AddSvg(svg =>
        {
            // -----------------------------------------------------------------
            // 1️⃣ Define a filter (id = "blurFilter")
            // -----------------------------------------------------------------
            svg.Filter(filter =>
            {
                // 2️⃣ Add the <feGaussianBlur> primitive.
                //    stdDeviation = 4 (blur radius)
                filter.AddFeGaussianBlur(blur =>
                {
                    // The overload that receives an Action gives us the builder
                    // for the <feGaussianBlur> element.  Here we set the standard
                    // deviation and optionally a result name.
                    blur.StdDeviation(4);          // blur amount
                    blur.Result("blurResult");     // optional – name of the output
                });
            });

            // -----------------------------------------------------------------
            // 3️⃣ Use the filter on a simple rectangle (illustrative only)
            // -----------------------------------------------------------------
            svg.Rect(rect =>
            {
                rect.X(20);
                rect.Y(20);
                rect.Width(200);
                rect.Height(100);
                rect.Fill("steelblue");

                // Apply the filter defined above
                rect.Filter("url(#blurFilter)");
            });
        });

        // Save the SVG file
        doc.Save("BlurExample.svg");
    }
}
