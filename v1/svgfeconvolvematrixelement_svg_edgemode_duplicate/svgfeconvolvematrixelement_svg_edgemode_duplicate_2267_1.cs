using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        using (var document = new SVGDocument())
        {
            // 2. Add a rectangle that we will filter
            var rect = document.CreateElement("rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "180");
            rect.SetAttribute("height", "180");
            rect.SetAttribute("fill", "steelblue");
            document.RootElement.AppendChild(rect);

            // 3. Create a <filter> element
            var filter = document.CreateElement("filter");
            filter.SetAttribute("id", "blurEdge");
            document.RootElement.AppendChild(filter);

            // 4. Add <feConvolveMatrix> to the filter and set edgeMode = duplicate
            filter.AddFeConvolveMatrix(
                // kernel matrix (3×3 sharpening example)
                new double[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 },
                // other optional parameters are left as null/default
                edgeMode: (EdgeMode)SVGFEConvolveMatrixElement.SVG_EDGEMODE_DUPLICATE,
                // optional callback to further customise the builder (not needed here)
                configure: null);

            // 5. Apply the filter to the rectangle
            rect.SetAttribute("filter", "url(#blurEdge)");

            // 6. Save the SVG
            document.Save("ConvolveMatrix_Duplicate.svg");
        }

        Console.WriteLine("SVG created – edgeMode = duplicate.");
    }
}
