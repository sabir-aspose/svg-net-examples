using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // A tiny SVG that defines a style rule.
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg'>
            <style>.cls{fill:red;stroke-width:2;}</style>
            <rect class='cls' width='100' height='100'/>
        </svg>";

        // Load the SVG document from a memory stream.
        using var doc = new SVGDocument();
        doc.Load(new MemoryStream(Encoding.UTF8.GetBytes(svgContent)));

        // Get the first <rect> element.
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The style declaration of the element (ICSSStyleDeclaration).
        ICSSStyleDeclaration styleDecl = rect.Style;

        // Retrieve the CSSValue for the 'fill' property.
        CSSValue fillValue = styleDecl.GetPropertyCSSValue("fill");

        // Ask the CSSValue which ECMAScript platform type it represents.
        Type platformType = fillValue.GetPlatformType();

        Console.WriteLine($"ECMAScript platform type for 'fill': {platformType}");
    }
}
