using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // for the TransformationType enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that we will animate
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        doc.Root.AppendChild(rect);

        // 3. Build an <animateTransform> element that rotates the rectangle
        var animateBuilder = new SVGAnimateTransformElementBuilder()
                                 .Type(TransformationType.Rotate);   // set the 'type' attribute

        // 4. (Optional) set other standard animation attributes directly on the element
        //    (e.g., from/to/dur) – these are not shown in the extracted docs,
        //    but you can use the underlying SVGAnimateTransformElement if needed.

        // 5. Attach the built animation element to the rectangle
        //    The builder inherits from SVGElementBuilder<T>, which provides a Build() method.
        rect.AppendChild(animateBuilder.Build());

        // 6. Save the SVG file
        doc.Save("AnimatedRect.svg");
    }
}
