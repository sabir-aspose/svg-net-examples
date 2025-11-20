using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file – this creates the *root* browsing context.
        using (var rootDoc = new SVGDocument("root.svg"))
        {
            // The root document’s browsing context has no parent.
            IBrowsingContext rootContext = rootDoc.BrowsingContext;
            Console.WriteLine($"Root context parent is null? {rootContext.Parent == null}");

            // 2. Obtain an inner <svg> element that hosts its own browsing context.
            //    (In a real scenario you would locate the element you need.)
            ISvgElement innerSvg = (ISvgElement)rootDoc.RootElement;   // placeholder

            // 3. The inner <svg> element exposes its own browsing context.
            IBrowsingContext childContext = innerSvg.BrowsingContext;

            // 4. The Parent property now points to the root context.
            Console.WriteLine($"Child context parent is the root? " +
                              $"{object.ReferenceEquals(childContext.Parent, rootContext)}");
        }
    }
}
