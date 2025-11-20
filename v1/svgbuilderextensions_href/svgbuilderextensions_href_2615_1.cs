using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get the root <svg> builder.
        var rootBuilder = doc.RootElement.Builder();

        // 3. Add a hyperlink (<a>) element and set its href attribute.
        rootBuilder.AddA(a =>
        {
            // 3a. Set the URL the <a> element should point to.
            a.Href("https://example.com");

            // 3b. Inside the <a>, add a simple rectangle (just for visual proof).
            //    The rectangle builder is part of the standard API, so we can chain it.
            a.AddRect(rect =>
            {
                rect.X(10).Y(10).Width(100).Height(50).Fill("steelblue");
            });
        });

        // 4. Save the SVG file.
        doc.Save("hyperlink.svg");
    }
}
