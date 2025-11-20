using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element (or any element that has a colour style)
        var root = doc.RootElement;

        // Obtain the computed style declaration for the element
        CSSStyleDeclaration style = root.GetComputedStyle();

        // Retrieve the CSS primitive value for the "fill" property
        CSSPrimitiveValue fillValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("fill");

        // Extract the RGB colour
        RGBColor rgb = fillValue.GetRGBColorValue();

        // Output the colour components (the RGBColor class provides Red, Green, Blue properties)
        Console.WriteLine($"Fill colour – R:{rgb.Red}, G:{rgb.Green}, B:{rgb.Blue}");

        // Example of changing the colour to a lighter shade
        rgb.Red   = Math.Min(255, rgb.Red   + 30);
        rgb.Green = Math.Min(255, rgb.Green + 30);
        rgb.Blue  = Math.Min(255, rgb.Blue  + 30);

        // Write the modified colour back to the style
        fillValue.SetRGBColorValue(rgb);
        style.SetProperty("fill", fillValue, true);

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
