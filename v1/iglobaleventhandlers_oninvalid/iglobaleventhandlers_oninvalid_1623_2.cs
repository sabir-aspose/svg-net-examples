using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // 2. The root <svg> element implements IGlobalEventHandlers
        IGlobalEventHandlers svgRoot = doc.RootElement as IGlobalEventHandlers;
        if (svgRoot == null)
        {
            Console.WriteLine("Root element does not implement IGlobalEventHandlers.");
            return;
        }

        // 3. Subscribe to the OnInvalid event
        svgRoot.OnInvalid += (sender, args) =>
        {
            Console.WriteLine("OnInvalid event fired for element: " + ((SvgElement)sender).Id);
        };

        // 4. (Illustrative) make the element invalid – e.g., add a required attribute
        //    that the SVG engine will treat as invalid during rendering/validation.
        //    The actual validation is performed when the document is processed.
        doc.RootElement.SetAttribute("required", "true");

        // Force a re‑render or validation step (depends on your workflow)
        // Here we simply save the document; during saving the engine may run validation.
        doc.Save("output.svg");

        Console.WriteLine("Document saved – if the element was invalid, the handler ran.");
    }
}
