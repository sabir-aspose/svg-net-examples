using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // ICSSStyleDeclaration lives here

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        using (SVGDocument doc = new SVGDocument("sample.svg"))
        {
            // The root <svg> element – any other element could be used as well
            var root = doc.RootElement;          // SVGSVGElement

            // Retrieve (or create) the override style for the root element.
            // No pseudo‑element is required, so we pass null.
            ICSSStyleDeclaration overrideStyle = doc.GetOverrideStyle(root, null);

            // At this point you can read or modify the style.
            // For demonstration we just output a simple confirmation.
            Console.WriteLine("Override style object obtained for the root element.");
        }
    }
}
