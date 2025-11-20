using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a custom frequency property.
        // Example snippet inside the SVG:
        // <svg ...><rect id="box" style="animation-frequency: 3.5Hz;" /></svg>
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the element that holds the style we want to read.
        SvgElement rect = doc.GetElementById("box");

        // Obtain the CSS style declaration for that element.
        CSSStyleDeclaration style = rect.GetStyle();

        // Retrieve the CSS value for the custom property "animation-frequency".
        CSSPrimitiveValue freqValue = style.GetPropertyCSSValue("animation-frequency");

        // Verify that the value is expressed in Hertz.
        if (freqValue.PrimitiveType == CSSPrimitiveValue.CSS_HZ)
        {
            // Extract the numeric part (e.g., 3.5) using the same unit constant.
            float hz = freqValue.GetFloatValue(CSSPrimitiveValue.CSS_HZ);
            Console.WriteLine($"Animation frequency = {hz} Hz");
        }
        else
        {
            Console.WriteLine("The property is not a frequency expressed in Hz.");
        }
    }
}
