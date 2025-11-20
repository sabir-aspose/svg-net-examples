using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <style> element with a @media rule
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // Get the first style sheet attached to the document (IStyleSheet)
            IStyleSheet styleSheet = doc.StyleSheets[0];

            // The style sheet’s media list (IMediaList)
            IMediaList mediaList = styleSheet.Media;

            // The textual representation – comma‑separated media types
            string mediaText = mediaList.MediaText;

            Console.WriteLine("Style sheet media list: " + mediaText);
            // Example output:  Style sheet media list: screen, print
        }
    }
}
