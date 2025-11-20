using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // 1. Create a builder and add a brightness filter (increase brightness by 30%)
        var filterBuilder = new FilterValueListBuilder()
                                .Brightness(0.30);   // 30 % brighter

        // 2. (Optional) chain more filters – here we also add a blur for demo
        // filterBuilder.Blur(2.0);

        // 3. Build the SVG filter function string
        string filterValue = filterBuilder.Build();

        // 4. Load an SVG document (replace with your own file/path)
        var document = new SVGDocument("input.svg");

        // 5. Apply the filter to a specific element, e.g., the first <rect>
        var rect = document.RootElement.GetElementsByTagName("rect")[0];
        rect.SetAttribute("filter", $"url('data:image/svg+xml;utf8,<svg xmlns=\"http://www.w3.org/2000/svg\"><filter id=\"f1\"><feComponentTransfer>{filterValue}</feComponentTransfer></filter></svg>#f1')");

        // 6. Save the modified SVG
        document.Save("output.svg");
    }
}
