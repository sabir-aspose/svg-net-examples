using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Builder;      // Contains RuleBuilder

class Program
{
    static void Main()
    {
        // Create a RuleBuilder and add a few CSS properties
        var rule = new RuleBuilder();
        rule.Attribute("fill", "#ff0000");          // red fill
        rule.Attribute("stroke", "none");          // no stroke
        rule.Attribute("stroke-width", "2px");     // (ignored because stroke is none)

        // Build the final CSS string
        string css = rule.Build();

        // Output the result – you could assign this to an SVG element's style attribute
        Console.WriteLine("Generated CSS rule:");
        Console.WriteLine(css);
        // Expected output:  fill:#ff0000;stroke:none;stroke-width:2px;
    }
}
