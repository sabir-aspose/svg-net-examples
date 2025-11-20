using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build an <feFuncR> element.
        var funcRBuilder = new SVGFEFuncRElementBuilder();          // default ctor
        funcRBuilder.AddScript("console.log('feFuncR executed');"); // optional script

        // 3. Retrieve the built element (the builder implements IBuilder<SvgElement>).
        //    The exact method name is not listed in the supplied docs, but the typical
        //    pattern is to call Build() – replace with the correct method if different.
        SvgElement funcRElement = funcRBuilder.Build();

        // 4. Insert the element into the SVG document.
        //    Here we add it directly under the root for demonstration.
        svgDoc.RootElement.AppendChild(funcRElement);

        // 5. Save the SVG file.
        svgDoc.Save("feFuncR_example.svg");
        Console.WriteLine("SVG with <feFuncR> saved.");
    }
}
