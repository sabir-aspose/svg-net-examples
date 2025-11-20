using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a hyperlink (<a>) that points to an external image.
        var link = new SvgLinkBuilder()
                       .SetHref("https://example.com/logo.svg")   // target URL
                       .SetShow(XLinkShow.New)                    // ← use the enum
                       .Build();                                   // creates the <a> element

        // 3. Add a simple rectangle inside the link so the user can click it.
        var rect = new SvgRectBuilder()
                       .SetX(10).SetY(10).SetWidth(200).SetHeight(100)
                       .SetFill("lightgray")
                       .Build();

        link.AppendChild(rect);
        doc.RootElement.AppendChild(link);

        // 4. Save the SVG file.
        doc.Save("link-demo.svg");
        Console.WriteLine("SVG with XLinkShow.New saved as link-demo.svg");
    }
}
