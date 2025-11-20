using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder.
        var filterBuilder = new FilterValueListBuilder();

        // 2️⃣ Add an invert filter – 80 % inversion.
        filterBuilder.Invert(80);

        // (Optional) you can chain more filters, e.g.:
        // filterBuilder.Brightness(20).Saturate(150);

        // 3️⃣ Build the final filter string.
        string filterValue = filterBuilder.Build();

        // 4️⃣ Use the string in an SVG element (example only – setting the attribute).
        //    Here we create a simple SVG document with a rectangle and apply the filter.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", $"url('#myFilter')");

        // Define the filter element that uses the generated filter value.
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        var feComponentTransfer = doc.CreateElement("feComponentTransfer");
        var feFuncR = doc.CreateElement("feFuncR");
        feFuncR.SetAttribute("type", "table");
        feFuncR.SetAttribute("tableValues", filterValue); // <-- our invert value
        // (repeat for G and B if needed)
        feComponentTransfer.AppendChild(feFuncR);
        filter.AppendChild(feComponentTransfer);
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // Save the SVG (optional).
        doc.Save("invert-example.svg");
        Console.WriteLine($"Filter string: {filterValue}");
    }
}
