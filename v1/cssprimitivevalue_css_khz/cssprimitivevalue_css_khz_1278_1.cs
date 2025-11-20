using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document that contains a custom CSS property
        //    with a frequency expressed in kHz.
        var svg = new SvgDocument();
        var rect = svg.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        // Add a custom style: frequency: 3.2kHz;
        rect.SetAttribute("style", "frequency: 3.2kHz;");
        svg.RootElement.AppendChild(rect);

        // 2. Obtain the CSSStyleDeclaration for the element.
        //    The style attribute is parsed automatically.
        var styleDecl = (CSSStyleDeclaration)rect.GetProperty("style");

        // 3. Get the CSSPrimitiveValue that represents the “frequency” property.
        CSSPrimitiveValue freqValue = styleDecl.GetPropertyCSSValue("frequency");

        // 4. Verify that the primitive type is kHz.
        if (freqValue.PrimitiveType == CSSPrimitiveValue.CSS_KHZ)
        {
            // 5. Retrieve the numeric part (float) of the value.
            float freqInKHz = freqValue.GetFloatValue();
            Console.WriteLine($"Frequency = {freqInKHz} kHz");
        }
        else
        {
            Console.WriteLine("The property is not expressed in kHz.");
        }
    }
}
