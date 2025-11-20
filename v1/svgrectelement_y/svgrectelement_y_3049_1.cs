using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a <rect> element (x=20, y=40, width=150, height=80)
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.X.BaseVal.NewValue = 20;          // X position
        rect.Y.BaseVal.NewValue = 40;          // Y position  <-- the property we are interested in
        rect.Width.BaseVal.NewValue = 150;    // width
        rect.Height.BaseVal.NewValue = 80;    // height
        doc.RootElement.AppendChild(rect);

        // 3. Retrieve the Y coordinate via SVGRectElement.Y
        SVGAnimatedLength yAnim = rect.Y;          // returns SVGAnimatedLength
        double yValue = yAnim.BaseVal.NewValue;    // the static (base) Y value

        Console.WriteLine($"Rectangle Y position = {yValue}");

        // 4. (Optional) Save the SVG to a file
        doc.Save("output.svg");
    }
}
