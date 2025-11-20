using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an empty SVG document (or any existing one)
        var doc = new SVGDocument();

        // Get the CSS stylesheet of the document (creates one if missing)
        var styleSheet = (ICSSStyleSheet)doc.StyleSheets[0] ?? doc.CreateStyleSheet();

        // Create a new @keyframes rule named "move"
        var keyframesRule = (ICSSKeyframesRule)styleSheet.InsertRule("@keyframes move {}", 0);

        // Append a key‑frame at 0% (or "from")
        var fromRule = (ICSSKeyframeRule)keyframesRule.AppendRule("0%");
        fromRule.Style.SetProperty("transform", "translateX(0px)");
        fromRule.Style.SetProperty("opacity", "0");

        // Append a key‑frame at 100% (or "to")
        var toRule = (ICSSKeyframeRule)keyframesRule.AppendRule("100%");
        toRule.Style.SetProperty("transform", "translateX(200px)");
        toRule.Style.SetProperty("opacity", "1");

        // Verify that a rule can be found
        var found = keyframesRule.FindRule("50%");   // returns null because we didn't add it
        Console.WriteLine(found == null ? "50% rule not present" : "found");

        // Save the SVG (the generated CSS will be embedded)
        doc.Save("animation.svg");
    }
}
