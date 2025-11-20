using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a rectangle that will be the target of the view
        var rect = new SVGRectElement(doc);
        rect.Id = "myRect";
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(20);
        rect.Width = new SVGLength(100);
        rect.Height = new SVGLength(50);
        doc.RootElement.AppendChild(rect);

        // 3. Build a <view> element and set its viewTarget to the rectangle's id
        var viewBuilder = new SVGViewElementBuilder()
                              .ViewTarget("myRect")          // <-- sets viewTarget attribute
                              .ViewBox(new SVGRect(0, 0, 200, 200)); // optional viewBox

        SVGViewElement view = viewBuilder.Build(doc);
        doc.RootElement.AppendChild(view);

        // 4. Read back the viewTarget list from the created view element
        SVGStringList targets = view.ViewTarget;   // <-- property we are interested in
        Console.WriteLine("viewTarget contains {0} entry(ies):", targets.Length);
        foreach (var id in targets)
        {
            Console.WriteLine("  • " + id);
        }

        // (Optional) Resolve the target element using its id
        SVGElement targetElement = doc.GetElementById(targets[0]);
        Console.WriteLine("Resolved element type: " + targetElement.GetType().Name);
    }
}
