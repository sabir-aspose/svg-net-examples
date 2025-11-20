using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document (empty root <svg> element)
        var document = new SVGDocument();

        // 2️⃣ Build an <ellipse> element with the builder
        var ellipseBuilder = new SVGEllipseElementBuilder()
                                 .Cx(150, LengthType.Px)   // centre X = 150 px
                                 .Cy(100, LengthType.Px)   // centre Y = 100 px
                                 .Rx(80,  LengthType.Px)   // horizontal radius = 80 px
                                 .Ry(50,  LengthType.Px);  // vertical radius = 50 px

        // 3️⃣ The builder returns an SVGEllipseElement that can be added to the document.
        //    (SVGElementBuilder<T> provides a Build() method that yields the element.)
        SVGEllipseElement ellipse = ellipseBuilder.Build();

        // 4️⃣ Append the ellipse to the root <svg> element
        document.RootElement.AppendChild(ellipse);

        // 5️⃣ Save the SVG file
        document.Save("ellipse.svg");
        Console.WriteLine("SVG with ellipse saved as ellipse.svg");
    }
}
