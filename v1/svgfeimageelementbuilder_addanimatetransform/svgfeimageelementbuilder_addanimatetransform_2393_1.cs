using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder;   // contains the builder classes
using Aspose.Svg;           // for SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <feImage> element and add an animateTransform to it
        var feImageBuilder = new SVGFEImageElementBuilder()
            .AddAnimateTransform(a => 
                a.Type(TransformationType.Translate));   // animation type

        // 3. Append the built element to the SVG root (or to a <filter> you create)
        //    The Build() method is inherited from the generic SVGElementBuilder.
        doc.RootElement.AppendChild(feImageBuilder.Build());

        // 4. Save the SVG (optional – just to see the result)
        doc.Save("feImageWithAnimation.svg");
    }
}
