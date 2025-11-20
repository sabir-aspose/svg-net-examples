using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Rendering;

class AnimationControlDemo
{
    static void Main()
    {
        // 1. Load an SVG document that contains an animation.
        var doc = new SVGDocument("animated.svg");

        // 2. Get the root <svg> element.
        SVGSVGElement svgRoot = doc.RootElement as SVGSVGElement;

        // 3. Pause the animation by moving the animation clock to a fixed time.
        //    (Setting the current time stops the animation from progressing.)
        svgRoot.SetCurrentTime(2.0); // pause at 2 seconds

        // 4. Render the paused frame to a PNG (optional – just to see the result).
        using (var renderer = new SvgRenderer())
        {
            renderer.Render(doc, "paused.png");
        }

        // 5. Later, resume the animation.
        svgRoot.UnpauseAnimations();

        // 6. Render the resumed animation after a short delay (for demonstration).
        System.Threading.Thread.Sleep(500); // let the animation run a bit
        using (var renderer = new SvgRenderer())
        {
            renderer.Render(doc, "resumed.png");
        }

        Console.WriteLine("Paused and resumed animation frames saved.");
    }
}
