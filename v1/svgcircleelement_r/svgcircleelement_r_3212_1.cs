using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <circle>.
        //    (You can also create a document from scratch – the focus here is reading R.)
        var svg = new SVGDocument();
        svg.RootElement.AppendChild(
            svg.CreateElement("circle") as SVGCircleElement
        );

        // 2. Get the first <circle> element.
        var circle = (SVGCircleElement)svg.RootElement.GetElementsByTagName("circle")[0];

        // 3. Set the radius using the builder (optional – shows how the value gets stored).
        //    The builder is the way to *write* the radius; the R property is only for reading.
        var builder = new Aspose.Svg.Builder.SVGCircleElementBuilder()
                          .Cx(100)               // centre X
                          .Cy(80)                // centre Y
                          .R(40);                // radius = 40px
        // Apply the built attributes to the existing element.
        builder.ApplyTo(circle);

        // 4. Read the radius via the R property.
        //    BaseVal holds the static (non‑animated) value.
        double radius = circle.R.BaseVal.Value;   // radius = 40
        Console.WriteLine($"Circle radius = {radius} (unit: {circle.R.BaseVal.UnitType})");
    }
}
