using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SVGDocument();

        // 2️⃣ Add a path that will be used as the guide for the text
        var pathBuilder = new SVGPathElementBuilder()
            .SetD("M 10 80 C 40 10, 65 10, 95 80")   // simple cubic‑bezier curve
            .SetStroke("black")
            .SetFill("none")
            .SetId("myPath");                         // give the path an id

        // 3️⃣ Build the <textPath> element and attach a <tspan> with the actual text
        var textPathBuilder = new SVGTextPathElementBuilder()
            .AddTSpan(tspan => tspan
                .SetText("Hello, Aspose.SVG!")        // the visible text
                .SetFill("red"));                     // colour of the text

        // 4️⃣ Create a <text> element that references the path via the href attribute
        var textBuilder = new SVGTextElementBuilder()
            .SetX(0)                                   // optional positioning
            .SetY(0)
            .SetHref("#myPath")                        // link to the path defined above
            .AddChild(textPathBuilder);                // embed the built <textPath>

        // 5️⃣ Add the constructed elements to the document root
        doc.RootElement
            .AddChild(pathBuilder)                     // <path id="myPath" …/>
            .AddChild(textBuilder);                    // <text><textPath>…</textPath></text>

        // 6️⃣ Save the SVG file
        doc.Save("TextPathExample.svg");
    }
}
