using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // for Document and SvgElement

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document (800 × 600 px)
        var doc = new Document(800, 600);

        // 2️⃣ Build an <ellipse> element
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(400)               // centre X
                                 .Cy(300)               // centre Y
                                 .Rx(150)               // horizontal radius
                                 .Ry(100);              // vertical radius

        // 3️⃣ Create the element and add it to the document root
        SvgElement ellipse = ellipseBuilder.Build(doc);
        doc.Root.AppendChild(ellipse);

        // 4️⃣ Save the SVG file
        doc.Save("ellipse.svg");
        Console.WriteLine("SVG with ellipse saved.");
    }
}
