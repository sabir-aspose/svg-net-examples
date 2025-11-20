using System;
using System.Threading;
using Aspose.Svg;
using Aspose.Svg.Dom;

class PauseResumeDemo
{
    static void Main()
    {
        // Load an SVG that contains an animation (e.g. <animate> or SMIL)
        var doc = new SVGDocument("animated.svg");

        // The root <svg> element – the object that controls the animation clock
        SVGSVGElement root = doc.RootElement as SVGSVGElement;

        // -------------------------------------------------
        // 1. Pause all animations
        root.PauseAnimations();
        Console.WriteLine($"Animations paused? {root.AnimationsPaused()}"); // true

        // Keep the SVG frozen for a moment (simulating user‑action)
        Thread.Sleep(2000);

        // -------------------------------------------------
        // 2. Resume the animations
        root.UnpauseAnimations();
        Console.WriteLine($"Animations paused? {root.AnimationsPaused()}"); // false

        // Optionally render the SVG to verify the animation continues
        using (var renderer = new Aspose.Svg.Rendering.SvgRenderer())
        {
            renderer.Render(doc, "output.png");
        }
    }
}
