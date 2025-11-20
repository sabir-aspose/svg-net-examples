using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (SVGDocument, SVGSVGElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains SMIL animations
        var doc = new SVGDocument("animation.svg");

        // 2. The root <svg> element is an SVGSVGElement
        SVGSVGElement svg = doc.RootElement as SVGSVGElement;

        // 3. Pause the animations (just to demonstrate the flow)
        svg.PauseAnimations();
        Console.WriteLine($"Animations paused? {svg.AnimationsPaused()}");   // true

        // ... do other work while the animation is stopped ...

        // 4. Un‑pause (resume) the animations
        svg.UnpauseAnimations();
        Console.WriteLine($"Animations paused? {svg.AnimationsPaused()}");   // false

        // 5. Optionally render or save the document here
        // doc.RenderToFile("output.png");
    }
}
