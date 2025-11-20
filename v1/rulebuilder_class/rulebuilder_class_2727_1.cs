using System;
using Aspose.Svg;               // core Aspose.SVG namespace
using Aspose.Svg.Builder;      // RuleBuilder lives here

class Program
{
    static void Main()
    {
        // Create a new builder
        var rule = new RuleBuilder();

        // Add a few CSS properties
        rule.Attribute("fill", "#ff0000");          // red fill
        rule.Attribute("stroke", "none");           // no stroke
        rule.Attribute("stroke-width", "2px");      // (won’t appear because stroke is none)

        // Build the final CSS string
        string css = rule.Build();

        Console.WriteLine("Generated CSS rule:");
        Console.WriteLine(css);
        // Output: fill:#ff0000;stroke:none;
    }
}
