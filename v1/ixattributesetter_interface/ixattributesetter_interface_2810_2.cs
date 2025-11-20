using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Obtain a rectangle builder from the document
        //    (RectBuilder implements IXAttributeSetter via IAttributeSetter)
        IRectAttributeSetter rectBuilder = svgDoc.RootElement
                                                   .AddRect()
                                                   .SetWidth("100")
                                                   .SetHeight("50");

        // 3. Set the 'x' attribute using the IXAttributeSetter contract
        //    (the underlying method comes from IAttributeSetter)
        ((IAttributeSetter)rectBuilder).Attribute("x", "30");

        // 4. (Optional) set other attributes normally
        rectBuilder.SetFill("steelblue");

        // 5. Save the SVG to a file
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG file created.");
    }
}
