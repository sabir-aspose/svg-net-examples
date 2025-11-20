using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new filter‑value builder
        var filterBuilder = new FilterValueListBuilder();

        // 2. Add a 70 % grayscale filter (you can chain more calls here)
        filterBuilder.Grayscale(70);

        // 3. Build the final filter string
        string filterCss = filterBuilder.Build();

        // 4. Show the result – this string can be assigned to the
        //    “filter” attribute or CSS style of any SVG element.
        Console.WriteLine("CSS filter value: " + filterCss);
        // Example output: CSS filter value: grayscale(70%)
    }
}
