using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Builder;        // Builder extensions (including Id)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <circle> element.
        //    SvgCircleBuilder implements ISVGElementBuilder & ICoreAttributeSetter,
        //    so the Id extension method is available.
        var circleBuilder = new SvgCircleBuilder()
                                .Id("myCircle")      // <-- set the unique id
                                .Cx(50)              // centre X (example, not required for Id)
                                .Cy(50)              // centre Y
                                .R(40);              // radius

        // 3. Append the built circle to the document's root <svg> element.
        svgDoc.RootElement.AppendChild(circleBuilder.Build());

        // 4. Save the SVG file.
        svgDoc.Save("example.svg");

        Console.WriteLine("SVG file created with element id='myCircle'.");
    }
}
