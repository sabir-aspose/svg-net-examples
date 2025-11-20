using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Builder.Enums;   // for the WhiteSpace enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Add a <text> element to the root.
        //    The AddText method returns a builder that implements
        //    IAttributeSetter & IPresentationAttributeSetter.
        var textBuilder = svgDoc.RootElement
                               .AddText("Hello   world!\nSecond line")
                               .X(10)               // position the text
                               .Y(30);

        // 3. Set the white‑space handling mode.
        //    Here we preserve all spaces and line‑feeds (pre‑formatted text).
        textBuilder.WhiteSspace(WhiteSpace.Pre);

        // 4. Save the SVG file.
        svgDoc.Save("white-space-example.svg");
        Console.WriteLine("SVG saved.");
    }
}
