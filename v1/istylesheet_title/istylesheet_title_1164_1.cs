using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <style> element in the document
        //    (SVGStyleElement derives from Element)
        SVGStyleElement styleElement = null;
        foreach (var node in doc.RootElement.ChildNodes)
        {
            if (node is SVGStyleElement se)
            {
                styleElement = se;
                break;
            }
        }

        if (styleElement == null)
        {
            Console.WriteLine("No <style> element found.");
            return;
        }

        // 3. Get the associated style sheet
        IStyleSheet sheet = styleElement.Sheet;

        // 4. Read the advisory title
        string title = sheet.Title;   // <-- IStyleSheet.Title

        Console.WriteLine($"Style sheet title: {title}");
    }
}
