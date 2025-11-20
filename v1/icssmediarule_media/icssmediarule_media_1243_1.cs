using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element with a @media rule.
        // (Replace "sample.svg" with your own file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <style> element.
        var styleElem = (SvgStyleElement)doc.GetElementsByTagName("style")[0];

        // The style element holds a parsed CSS style sheet.
        ICSSStyleSheet styleSheet = styleElem.StyleSheet;

        // Walk through the top‑level CSS rules looking for a media rule.
        foreach (ICSSRule rule in styleSheet.CssRules)
        {
            if (rule is ICSSMediaRule mediaRule)
            {
                // ----- the API we are interested in -----
                IMediaList mediaList = mediaRule.Media;   // <-- Media property

                // Show the media types that the rule applies to.
                Console.WriteLine("Media types for this @media block: " +
                                  mediaList.MediaText);
                // Example output:  Media types for this @media block: screen, print
            }
        }
    }
}
