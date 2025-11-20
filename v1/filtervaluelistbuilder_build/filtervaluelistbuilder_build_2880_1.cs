// Example: create a filter string “blur(4px) brightness(1.2) saturate(150%)”
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create the builder and add the desired filter functions
        var filterBuilder = new FilterValueListBuilder()
                               .Blur(4)          // blur radius = 4px
                               .Brightness(1.2) // increase brightness by 20 %
                               .Saturate(1.5);  // 150 % saturation

        // 2️⃣ Build the final filter expression
        string filterValue = filterBuilder.Build();

        // 3️⃣ Use the string – for demonstration we just print it
        System.Console.WriteLine($"filter: {filterValue};");
        // Output: filter: blur(4px) brightness(1.2) saturate(150%);

        // In a real scenario you could assign it to an SVG element, e.g.:
        // svgElement.SetAttribute("filter", filterValue);
    }
}
