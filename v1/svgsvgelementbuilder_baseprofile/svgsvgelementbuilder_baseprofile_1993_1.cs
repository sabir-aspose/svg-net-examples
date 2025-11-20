using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var document = new Document();

        // 2. Build the root <svg> element and set the baseProfile attribute
        var svgRoot = new SVGSVGElementBuilder()
                        .BaseProfile(1.1)          // sets baseProfile="1.1"
                        .Build(document);         // adds the element to the document

        // 3. (Optional) Save the document to a file
        document.Save("output.svg");
        Console.WriteLine("SVG file created with baseProfile=\"1.1\".");
    }
}
