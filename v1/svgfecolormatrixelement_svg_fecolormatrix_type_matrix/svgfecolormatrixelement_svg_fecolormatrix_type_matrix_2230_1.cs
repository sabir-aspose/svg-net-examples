using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Define a filter that contains a <feColorMatrix> with type="matrix".
        var filter = doc.RootElement
            .AddFilter()                     // creates <filter id="f1">
            .AddFeColorMatrix()              // creates <feColorMatrix>
            .TypeAndValues(                  // sets type="matrix" + the 20 numbers
                ColorMatrixOperation.Matrix,
                // identity matrix – leaves colours unchanged
                1, 0, 0, 0, 0,
                0, 1, 0, 0, 0,
                0, 0, 1, 0, 0,
                0, 0, 0, 1, 0);

        // 3️⃣ Draw a simple rectangle and apply the filter.
        doc.RootElement
            .AddRectangle(50, 50, 200, 100)   // <rect x="50" y="50" width="200" height="100">
            .SetAttribute("fill", "orange")
            .SetAttribute("filter", $"url(#{filter.Id})");

        // 4️⃣ Save the SVG.
        doc.Save("matrix-filter.svg");
    }
}
