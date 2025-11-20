using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM types (SVGDocument, IGlobalEventHandlers)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any SVG that contains a media element).
        var doc = new SvgDocument("sample.svg");

        // 2. The root <svg> element implements IGlobalEventHandlers.
        IGlobalEventHandlers root = doc.RootElement as IGlobalEventHandlers;

        if (root != null)
        {
            // 3. Subscribe to the OnProgress event.
            root.OnProgress += (sender, args) =>
            {
                Console.WriteLine("Progress event fired for element: " + ((SvgElement)sender).TagName);
            };

            // 4. Render or otherwise process the document so that progress can occur.
            //    (Rendering triggers loading of external resources and raises OnProgress.)
            var renderer = new Aspose.Svg.Rendering.SvgRenderer();
            renderer.Render(doc, "output.png");
        }
        else
        {
            Console.WriteLine("Root element does not implement IGlobalEventHandlers.");
        }
    }
}
