using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Dom;                 // SVG DOM
using Aspose.Svg.Dom.Views;           // IAbstractView, IDocumentView
using Aspose.Svg.Dom.Css;             // IViewCSS, CssStyleDeclaration

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        SvgDocument svgDoc = new SvgDocument("sample.svg");

        // 2. The document implements IDocumentView – cast to it.
        IDocumentView docView = (IDocumentView)svgDoc;

        // 3. Obtain the default view (may be null if the document has none).
        IAbstractView defaultView = docView.DefaultView;

        // 4. The default view can be a CSS view; use it to query styles.
        if (defaultView is IViewCSS cssView)
        {
            // Find the first <rect> element in the document.
            SvgElement rect = svgDoc.RootElement
                                   .GetElementsByTagName("rect")[0] as SvgElement;

            // 5. Get the full computed style for the element.
            CssStyleDeclaration fullStyle = cssView.GetComputedStyle(rect);

            // 6. Or get the computed value of a single property (e.g., "fill").
            CssStyleDeclaration fillStyle = cssView.GetComputedStyle(rect, "fill");

            Console.WriteLine($"Rect fill colour: {fillStyle.GetPropertyValue("fill")}");
        }
        else
        {
            Console.WriteLine("The document does not provide a CSS view.");
        }
    }
}
