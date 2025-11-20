using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first element that has a CSS 'clip' property.
        // For the purpose of this demo we just pick the first element.
        var element = doc.RootElement.FirstChild as Element;
        if (element == null) return;

        // Obtain the computed style for the element.
        // The style object implements the CSS2 properties interface.
        var style = element.GetComputedStyle();

        // The 'clip' property is a rect() value – it is exposed as a Rect object.
        // (The Cast is safe because we know the property type.)
        Rect clipRect = style.Clip as Rect;
        if (clipRect == null) 
        {
            Console.WriteLine("Element has no 'clip' rect.");
            return;
        }

        // Access the Top coordinate of the rect.
        CSSPrimitiveValue topValue = clipRect.Top;

        // The CSSPrimitiveValue can be inspected or modified.
        // Here we just print its string representation.
        Console.WriteLine($"Clip rect top = {topValue.GetCssText()}");
    }
}
