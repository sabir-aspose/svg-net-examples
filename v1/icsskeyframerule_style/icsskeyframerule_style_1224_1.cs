using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an @keyframes rule
        var doc = new SVGDocument("animation.svg");

        // 2. Get the first stylesheet (IDocumentCSS is exposed via DocumentStyle)
        var styleSheet = doc.DocumentStyle as ICSSStyleSheet;
        if (styleSheet == null) return;

        // 3. Find the @keyframes rule by its name (e.g. "move")
        ICSSKeyframesRule keyframes = null;
        foreach (ICSSRule rule in styleSheet.CSSRules)
        {
            if (rule is ICSSKeyframesRule kf && kf.Name == "move")
            {
                keyframes = kf;
                break;
            }
        }
        if (keyframes == null) return;

        // 4. Locate a particular key‑frame (e.g. "50%")
        ICSSKeyframeRule frame = keyframes.FindRule("50%");
        if (frame == null) return;

        // 5. Access the style declaration of that key‑frame
        ICSSStyleDeclaration style = frame.Style;

        // 6. Output the raw CSS text of the declaration (for demonstration)
        Console.WriteLine($"Keyframe '{frame.KeyText}' style: {style}");
    }
}
