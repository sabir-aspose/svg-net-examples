using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder.
        var filterBuilder = new FilterValueListBuilder();

        // 2️⃣ Add a blur filter – 8‑pixel standard deviation.
        filterBuilder.Blur(8.0);

        // (Optional) you can chain more filters, e.g.:
        // filterBuilder.Brightness(1.2).Contrast(0.9);

        // 3️⃣ Build the final filter string.
        string filterValue = filterBuilder.Build();

        // 4️⃣ Load an SVG document (any simple SVG will do).
        var doc = new SVGDocument("sample.svg");

        // 5️⃣ Apply the filter string to a target element, e.g. the root <svg>.
        doc.RootElement.SetAttribute("filter", $"url('data:image/svg+xml;utf8,<svg xmlns=\"http://www.w3.org/2000/svg\"><filter id=\"f\"><feGaussianBlur stdDeviation=\"8\"/></filter></svg>#f')");

        // For demonstration, we simply print the generated filter value.
        Console.WriteLine("Generated filter value: " + filterValue);
    }
}
