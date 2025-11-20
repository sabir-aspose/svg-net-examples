using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class FontFamilyDemo
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // Assume the SVG contains a <style> block with a @font-face rule.
        // Retrieve the first CSS rule that implements ICSSFontFaceRule.
        ICSSFontFaceRule fontFaceRule = null;
        foreach (ICSSRule rule in doc.StyleSheets[0].CssRules)
        {
            if (rule is ICSSFontFaceRule ff) { fontFaceRule = ff; break; }
        }

        // If a @font-face rule was found, change its font‑family.
        if (fontFaceRule != null)
        {
            // The Style property implements ICSS2Properties.
            fontFaceRule.Style.FontFamily = "Arial, Helvetica, sans-serif";
        }

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
