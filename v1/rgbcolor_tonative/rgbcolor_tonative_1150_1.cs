using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains a style with an rgba() value.
        const string svgContent = @"<svg width='100' height='100'>
                                      <rect id='r' width='100' height='100' style='fill:rgba(10,20,30,0.5)'/>
                                    </svg>";
        using var document = new SVGDocument(svgContent);

        // 2. Get the <rect> element and its fill style.
        var rect = document.RootElement.GetElementsByTagName("rect")[0];
        var style = rect.GetAttribute("style");               // "fill:rgba(10,20,30,0.5)"
        var cssStyle = new CSSStyleDeclaration(style);

        // 3. Extract the fill value as an RGBColor object.
        var fillValue = (CSSPrimitiveValue)cssStyle.GetPropertyValue("fill");
        var rgbColor = (RGBColor)fillValue.GetRGBColor();     // RGBColor interface

        // 4. Convert to the native Aspose.SVG Color.
        Color nativeColor = rgbColor.ToNative();

        // 5. Show the native color (RGBA components are printed by ToString()).
        Console.WriteLine($"Native color: {nativeColor}");
        // Example output: Native color: Color [A=128, R=10, G=20, B=30]
    }
}
