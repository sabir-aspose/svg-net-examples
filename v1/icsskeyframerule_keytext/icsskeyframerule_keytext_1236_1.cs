using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that already contains a <style> with @keyframes
        var doc = new SVGDocument("animation.svg");

        // Get the first style sheet (there may be more than one)
        var styleSheet = doc.StyleSheets[0] as CSSStyleSheet;
        if (styleSheet == null) return;

        // Find the @keyframes rule named "move"
        var keyframesRule = styleSheet.FindRule("@keyframes move") as ICSSKeyframesRule;
        if (keyframesRule == null) return;

        // -------------------------------------------------
        // 1. Read an existing key‑frame selector (KeyText)
        // -------------------------------------------------
        var existingKey = keyframesRule.FindRule("0%"); // rule for 0%
        Console.WriteLine($"Existing key selector: {existingKey?.KeyText}");

        // -------------------------------------------------
        // 2. Append a new key‑frame at 75%
        // -------------------------------------------------
        // The string passed to AppendRule must contain the selector and a block.
        // Only the selector part is stored in KeyText; the block becomes the Style.
        keyframesRule.AppendRule("75% { transform: translateX(150px); }");

        // Retrieve the rule we just added
        var newKey = keyframesRule.FindRule("75%");
        Console.WriteLine($"New key selector: {newKey?.KeyText}");

        // -------------------------------------------------
        // 3. Inspect the style of the new key‑frame
        // -------------------------------------------------
        var styleDecl = newKey?.Style;
        if (styleDecl != null)
        {
            // Example: read the value of the 'transform' property
            string transform = styleDecl.GetPropertyValue("transform");
            Console.WriteLine($"Transform at 75%: {transform}");
        }

        // (Optional) Save the modified SVG
        doc.Save("animation_modified.svg");
    }
}
