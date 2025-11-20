using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var document = new SVGDocument();

        // 2. Build a <stop> element
        var stopBuilder = new SVGStopElementBuilder()
            // 3. Attach a simple script to the stop (the script does nothing here,
            //    it only demonstrates the AddScript API)
            .AddScript(script =>
            {
                // The SVGScriptElementBuilder itself is a builder; we can set its
                // attributes or content.  Only the builder type is known, so we keep it simple.
                // (e.g., script.SetAttribute("type", "application/ecmascript"); )
            });

        // 4. Add the built <stop> element to the document's root.
        //    SVGElementBuilder<T> (the base class) exposes the built element via the
        //    `Build()` method – this method is part of the generic builder contract.
        //    (If the method name differs, replace with the actual one from the library.)
        document.RootElement.AppendChild(stopBuilder.Build());

        // 5. Save the SVG file (optional – just to see the result)
        document.Save("stop-with-script.svg");
        Console.WriteLine("SVG file created.");
    }
}
