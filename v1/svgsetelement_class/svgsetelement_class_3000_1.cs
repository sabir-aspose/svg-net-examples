using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // for SVGDocument
using Aspose.Svg.Dom.Svg;      // for SVGSetElement

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Build a <set> element that changes the “fill” attribute of a target
        //    element (id="rect1") to red after 2 seconds.
        var setBuilder = new SVGSetElementBuilder()
            .SetTargetElementId("rect1")          // IAnimationTargetElementAttributeSetter
            .SetTargetAttributeName("fill")       // IAnimationTargetAttributeSetter
            .SetTo("red")                         // IAnimationEventAttributeSetter
            .SetBegin("2s")                       // IAnimationTimingAttributeSet
            .SetDur("0.1s");

        // 3. Append the constructed <set> element to the document root.
        SVGSetElement setElement = setBuilder.Build();
        doc.RootElement.AppendChild(setElement);

        // 4. (Optional) Inspect a generic property – e.g., the number of child nodes.
        Console.WriteLine($"Set element has {setElement.ChildElementCount} child elements.");

        // 5. Save the SVG.
        doc.Save("output.svg");
    }
}
