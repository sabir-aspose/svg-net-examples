using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Builder;        // Contains RuleBuilder

class Program
{
    static void Main()
    {
        // Create a new RuleBuilder instance
        var styleBuilder = new RuleBuilder();

        // Add / update CSS properties
        styleBuilder.Attribute("fill", "#ff0000");          // red fill
        styleBuilder.Attribute("stroke", "none");          // no stroke
        styleBuilder.Attribute("stroke-width", "2px");     // (will be ignored because stroke is none)

        // Build the final CSS style string
        string css = styleBuilder.Build();

        Console.WriteLine("Generated style rule:");
        Console.WriteLine(css);
        // Output: fill:#ff0000;stroke:none;stroke-width:2px;
    }
}
