using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document
        var root = doc.RootElement;                   // <svg> element

        // 2. Build an <feFuncG> element.
        var funcGBuilder = new SVGFEFuncGElementBuilder();

        // Optional: attach a simple script to the element.
        funcGBuilder.AddScript(script =>
        {
            script
                .Attribute("type", "application/ecmascript")
                .AddText("console.log('feFuncG executed');");
        });

        // 3. Create the concrete element and add it to the document.
        var funcGElement = funcGBuilder.Build(doc);
        root.AppendChild(funcGElement);   // place it wherever you need

        // 4. Save the SVG (for demonstration).
        doc.Save("output.svg");
        Console.WriteLine("SVG with <feFuncG> created.");
    }
}
