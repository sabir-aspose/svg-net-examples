using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var document = new SvgDocument();

        // 2. Create the <feTile> builder – the only member we know for sure exists
        SVGFETileElementBuilder tileBuilder = new SVGFETileElementBuilder();

        // 3. (Optional) – here you would normally set attributes such as X, Y, Width, Height,
        //    and add the builder to a <filter> element, then apply the filter to graphics.
        //    Those methods are part of the full API but are not listed in the supplied docs.

        Console.WriteLine("SVGFETileElementBuilder instance created successfully.");
    }
}
