using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        using var doc = new SVGDocument();

        // 2. Build a <filter> element
        var filterBuilder = doc.RootElement
                               .CreateFilter()
                               .Id("myFilter");

        // 3. Add <feComponentTransfer> primitive
        var compTransferBuilder = filterBuilder
                                  .CreateComponentTransfer();

        // 4. Add a function for the red channel (<feFuncR>) and set its type to "linear"
        compTransferBuilder
            .CreateFuncR()
            .Type(ComponentTransferType.Linear)   // <-- sets the 'type' attribute
            .Slope(1.5)                           // example of another attribute
            .Intercept(0.0);

        // 5. Finish building the filter and attach it to a rectangle
        var rect = doc.RootElement
                      .CreateRect()
                      .X(10).Y(10).Width(200).Height(100)
                      .Fill("red")
                      .Filter("url(#myFilter)");

        // 6. Save the SVG
        doc.Save("ComponentTransfer.svg");

        // -------------------------------------------------
        // 7. Read back the type value (demonstrates the Type property)
        var feFuncR = compTransferBuilder.Element as SVGComponentTransferFunctionElement;
        if (feFuncR != null)
        {
            // The underlying enumeration value is stored in the BaseVal property
            // of SVGAnimatedEnumeration (exposed as .BaseVal in Aspose.SVG).
            ushort typeValue = feFuncR.Type.BaseVal;
            Console.WriteLine($"feFuncR type value = {typeValue}");
        }
    }
}
