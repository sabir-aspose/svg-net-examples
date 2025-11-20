using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new builder.
        var filterBuilder = new FilterValueListBuilder();

        // 2. Add a contrast filter – 30 % increase.
        filterBuilder.Contrast(30);

        // 3. (Optional) chain other filters, e.g. a blur.
        // filterBuilder.Blur(2.5).Opacity(80);

        // 4. Build the final filter function string.
        string filterValue = filterBuilder.Build();

        // 5. Show the result – this string can be used as the value of the
        //    “filter” attribute on any SVG element.
        Console.WriteLine("SVG filter value:");
        Console.WriteLine(filterValue);
    }
}
