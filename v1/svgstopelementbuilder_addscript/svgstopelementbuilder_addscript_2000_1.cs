using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a linear gradient element.
        var gradient = new SVGLinearGradientElementBuilder()
            .Id("myGrad")
            .X1("0%").Y1("0%")
            .X2("100%").Y2("0%");

        // 3. Build a <stop> element and attach a script to it.
        var stop = new SVGStopElementBuilder()
            .AddScript(script =>               // <-- AddScript usage
                script.Type("text/javascript") // set the script MIME type
                      .Href("https://example.com/stop.js")); // (optional, if you have an external script)

        // 4. Add the <stop> to the gradient and the gradient to the document.
        gradient.AddChild(stop);
        doc.RootElement.AppendChild(gradient.Build());

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("gradient-with-stop-script.svg");
    }
}
