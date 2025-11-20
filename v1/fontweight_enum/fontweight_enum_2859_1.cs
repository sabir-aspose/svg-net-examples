using System;
using Aspose.Svg.Builder;   // contains FontWeight
using Aspose.Svg;           // core namespace (required for any Aspose.SVG operation)

class Program
{
    static void Main()
    {
        // Choose a weight for the text – here we use the predefined “Bold” value.
        FontWeight weight = FontWeight.Bold;

        // Convert the enum to the CSS string that SVG expects.
        // The enum names match the CSS keywords, so a simple ToString() works.
        string cssFontWeight = weight.ToString().ToLower();   // "bold"

        // Build a style attribute that could be applied to an SVG <text> element.
        string styleAttribute = $"font-weight:{cssFontWeight};";

        // Demonstrate the result (in a real scenario you would assign this string
        // to the Style property of a text element while building the SVG).
        Console.WriteLine("SVG style attribute:");
        Console.WriteLine(styleAttribute);
    }
}
