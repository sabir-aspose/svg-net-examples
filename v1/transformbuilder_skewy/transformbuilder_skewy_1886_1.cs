using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a TransformBuilder and add a skewY of 30°
        TransformBuilder builder = new TransformBuilder()
                                        .SkewY(30);   // angle in degrees

        // 2. Get the SVG transform attribute string
        string transformAttr = builder.Build();   // result: "skewY(30)"

        // 3. (Optional) Apply the transform to an SVG element.
        //    Here we create a simple rectangle and set its Transform attribute.
        SvgDocument doc = new SvgDocument();
        var rect = doc.CreateElement("rect") as Aspose.Svg.Dom.SvgRectElement;
        rect.X = 10; rect.Y = 10; rect.Width = 100; rect.Height = 50;
        rect.Transform = transformAttr;          // <-- apply the skewY

        doc.RootElement.AppendChild(rect);
        doc.Save("skewed_rectangle.svg");
    }
}
