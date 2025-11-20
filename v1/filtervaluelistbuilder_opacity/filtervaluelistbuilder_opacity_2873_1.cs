using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new filter builder.
        var filterBuilder = new FilterValueListBuilder()
                                // 2. Add an opacity filter – 40 % opacity.
                                .Opacity(0.4)
                                // 3. (optional) chain other filters here, e.g.
                                // .Blur(2.0)
                                // .Contrast(1.2)
                                // 4. Build the <filter> element.
                                .Build();

        // 5. Save the filter definition to an SVG file (for demo purposes).
        //    The filter can later be referenced from any SVG element via its ID.
        var doc = new SvgDocument();
        doc.RootElement.AppendChild(filterBuilder);
        doc.Save("filter-with-opacity.svg");

        Console.WriteLine("SVG filter with opacity created successfully.");
    }
}
