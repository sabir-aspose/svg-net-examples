using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;               // for SVGDocument
using Aspose.Svg.Dom.Svg;           // for SVGAnimateTransformElement

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var doc = new SVGDocument();

        // 2. Build an <animateTransform> element that rotates a target object
        var animateBuilder = new SVGAnimateTransformElementBuilder()
                                 .Type(TransformationType.Rotate)   // ← set the transformation type
                                 .From("0")                         // start angle
                                 .To("360")                         // end angle
                                 .Dur("5s")                         // duration
                                 .RepeatCount("indefinite");        // loop forever

        // 3. Get the built element (the base class provides Build())
        SVGAnimateTransformElement animateElem = animateBuilder.Build();

        // 4. Attach the animation to a shape (e.g., a rectangle)
        var rect = new SVGRectElement(doc);
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");

        // The animation must reference the element it animates via the 'attributeName' attribute
        animateElem.SetAttribute("attributeName", "transform");
        rect.AppendChild(animateElem);   // <rect> now contains the <animateTransform>

        // 5. Add the rectangle (with its animation) to the SVG root
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG file
        doc.Save("animated-rotate.svg");
        Console.WriteLine("SVG with animateTransform saved.");
    }
}
