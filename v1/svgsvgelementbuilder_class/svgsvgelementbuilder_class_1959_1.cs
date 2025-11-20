using System;
using Aspose.Svg;                     // Document, SVGSVGElement, etc.
using Aspose.Svg.Builder;            // SVGSVGElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build the root <svg> element.
        var svgBuilder = new SVGSVGElementBuilder()
            .BaseProfile(1.2)                     // set baseProfile="1.2"
            .Attribute("width",  "200")           // width="200"
            .Attribute("height", "200")           // height="200"
            .Attribute("xmlns", "http://www.w3.org/2000/svg");

        // 3. Build the element and attach it to the document.
        SVGSVGElement rootSvg = svgBuilder.Build(doc);

        // (Optional) Add a simple child – a red circle.
        var circle = doc.CreateElement("circle") as Aspose.Svg.Dom.SVG.SVGCircleElement;
        circle.SetAttribute("cx", "100");
        circle.SetAttribute("cy", "100");
        circle.SetAttribute("r",  "80");
        circle.SetAttribute("fill", "red");
        rootSvg.AppendChild(circle);

        // 4. Save the SVG file.
        doc.Save("output.svg");
        Console.WriteLine("SVG file created: output.svg");
    }
}
