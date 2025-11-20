using System;
using Aspose.Svg;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var doc = new SvgDocument("input.svg");

        // 2. Obtain the user‑agent service that the document uses.
        //    The concrete type is UserAgentService, which implements IUserAgentService.
        var ua = doc.UserAgent as UserAgentService;

        // 3. Supply a custom CSS style sheet.
        //    This rule forces every <rect> element to be filled with blue.
        ua.UserStyleSheet = @"
            rect {
                fill: #0000FF !important;
            }";

        // 4. Render the modified document to a PNG (or any other format you need).
        //    The rendering step automatically takes the user‑style‑sheet into account.
        using var renderer = new Aspose.Svg.Rendering.Image.SvgImageRenderer(doc);
        renderer.Save("output.png");
    }
}
