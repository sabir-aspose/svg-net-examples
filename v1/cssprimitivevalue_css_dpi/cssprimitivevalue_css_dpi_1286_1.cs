using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a property using the dpi unit.
        //    (the SVG string is in‑line for brevity)
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
            <style>
                .highRes { image-resolution: 300dpi; }
            </style>
            <rect class='highRes' x='10' y='10' width='180' height='180' fill='lightblue'/>
        </svg>";

        // Parse the SVG document
        var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 2. Get the first element that has the style we defined (the <rect>)
        var rect = (SvgRectElement)document.RootElement.GetElementsByTagName("rect")[0];

        // 3. Access the computed style declaration for the element
        CSSStyleDeclaration style = rect.GetComputedStyle();

        // 4. Retrieve the CSS value for the property that uses the dpi unit
        CSSPrimitiveValue dpiValue = (CSSPrimitiveValue)style.GetPropertyCSSValue("image-resolution");

        // 5. Check that the primitive type is DPI and read the numeric part
        if (dpiValue.PrimitiveType == CSSPrimitiveValue.CSS_DPI)
        {
            float dotsPerInch = dpiValue.GetFloatValue();
            Console.WriteLine($"image-resolution = {dotsPerInch} dpi");
        }
        else
        {
            Console.WriteLine("The property is not expressed in dpi.");
        }
    }
}
