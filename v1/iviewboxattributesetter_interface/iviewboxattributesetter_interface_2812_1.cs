using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains IViewBoxAttributeSetter & IAttributeSetter

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. The root <svg> element builder implements IViewBoxAttributeSetter.
        //    (All root builders implement IAttributeSetter as well.)
        var rootBuilder = svgDoc.RootElement.Builder as IViewBoxAttributeSetter;

        if (rootBuilder == null)
            throw new InvalidOperationException("Root builder does not support viewBox.");

        // 3. Set the viewBox attribute – "minX minY width height".
        //    We use the generic Attribute method because the concrete
        //    SetViewBox method is not listed in the public docs.
        ((IAttributeSetter)rootBuilder).Attribute("viewBox", "0 0 300 150");

        // 4. (Optional) Add a simple rectangle so the viewBox effect is visible.
        var rectBuilder = svgDoc.RootElement
                               .AddChild("rect")
                               .Attribute("x", "0")
                               .Attribute("y", "0")
                               .Attribute("width", "300")
                               .Attribute("height", "150")
                               .Attribute("fill", "lightblue");

        // 5. Save the SVG file.
        svgDoc.Save("viewBox_example.svg");
        Console.WriteLine("SVG saved – check viewBox_example.svg");
    }
}
