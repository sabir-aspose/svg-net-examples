using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Load an SVG that contains a @counter-style rule.
        //    Example rule inside the SVG:
        //    @counter-style my‑dots {
        //        system: cyclic;
        //        glyphs: "•◦○";
        //    }
        // ------------------------------------------------------------
        using (var doc = new SVGDocument("counter.svg"))
        {
            // ------------------------------------------------------------
            // 2. Obtain the CSS view of the document.
            //    IDocumentCSS is the interface that gives access to style sheets.
            // ------------------------------------------------------------
            if (doc is IDocumentCSS cssDoc && cssDoc.StyleSheets.Count > 0)
            {
                // ------------------------------------------------------------
                // 3. Take the first style sheet (most SVGs have only one).
                // ------------------------------------------------------------
                ICSSStyleSheet sheet = cssDoc.StyleSheets[0];

                // ------------------------------------------------------------
                // 4. Walk through all CSS rules and look for a @counter-style rule.
                // ------------------------------------------------------------
                foreach (ICSSRule rule in sheet.CssRules)
                {
                    // Cast to ICSSCounterStyleRule – null if the rule is of another type.
                    var counterRule = rule as ICSSCounterStyleRule;
                    if (counterRule == null) continue;

                    // ------------------------------------------------------------
                    // 5. Read the glyphs string.
                    // ------------------------------------------------------------
                    string glyphs = counterRule.Glyphs;          // ← the property we are interested in
                    string name   = counterRule.Name;           // name of the counter style

                    Console.WriteLine($"Counter style \"{name}\" uses glyphs: {glyphs}");
                }
            }
        }
    }
}
