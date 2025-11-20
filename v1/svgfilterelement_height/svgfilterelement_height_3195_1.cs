using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for the fluent builder extensions
using Aspose.Svg.Filters;          // for SVGFilterElement

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SVGDocument();

        // 2. Build a <filter> element with a specific height (150 px)
        var filterBuilder = doc.RootElement
                               .AddDefs()
                               .AddFilter()
                               .Height(150);          // uses SVGBuilderExtensions.Height

        // 3. The builder returns the concrete filter element
        SVGFilterElement filter = filterBuilder.Element as SVGFilterElement;

        // 4. Read the Height property (SVGAnimatedLength)
        var heightAnimated = filter.Height;

        // 5. Output the base (static) value of the height
        Console.WriteLine($"Filter height = {heightAnimated.BaseVal.Value} {heightAnimated.BaseVal.UnitType}");
        // Expected output: Filter height = 150 Px
    }
}
