using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a <text> element (the container for our <tspan>)
        var textBuilder = new SVGTextElementBuilder()
            .X(10)               // position of the text (optional – shown for completeness)
            .Y(30)
            .Content("Hello, "); // initial text before the tspan

        // 3️⃣ Build the <tspan> element
        var tspanBuilder = new SVGTSpanElementBuilder()
            .AddA(a =>               // add an <a> child inside the <tspan>
            {
                a.Href = "https://example.com";
                a.Content("World");
            })
            .AddScript(s =>          // add a <script> child inside the <tspan>
            {
                s.Type = "application/ecmascript";
                s.Content("alert('SVG loaded');");
            });

        // 4️⃣ Attach the <tspan> to the <text>
        textBuilder.Add(tspanBuilder);

        // 5️⃣ Append the finished <text> element to the SVG root
        svgDoc.RootElement.AppendChild(textBuilder.Build());

        // 6️⃣ Save the SVG (optional – just to see the result)
        svgDoc.Save("tspan_example.svg");
    }
}
