using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces & extensions
using Aspose.Svg.Drawing;          // contains the FontWeight enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element with the builder pattern
        //    (SvgTextBuilder implements IAttributeSetter & IPresentationAttributeSetter)
        var textBuilder = new SvgTextBuilder(svgDoc)
            .Text("Bold text")                     // set the element content
            .FontWeight(FontWeight.Bold)           // <-- our call of interest
            .X(10)                                 // optional positioning
            .Y(30);

        // 3. Append the built element to the document root
        svgDoc.RootNode.AppendChild(textBuilder.Build());

        // 4. Save the SVG file (or stream)
        svgDoc.Save("BoldText.svg");
        Console.WriteLine("SVG file created.");
    }
}
