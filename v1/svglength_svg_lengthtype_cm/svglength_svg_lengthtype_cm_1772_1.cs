using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create an SVGLength that represents 3.5 cm
        double valueInCm = 3.5;
        SVGLength length = new SVGLength(valueInCm, SVGLength.SVG_LENGTHTYPE_CM);

        // 2. Use the length in an SVG attribute (e.g., width of a <rect>)
        string rectSvg = $"<rect x=\"0\" y=\"0\" width=\"{valueInCm}cm\" height=\"2cm\" " +
                         $"style=\"fill:lightblue;stroke:black;stroke-width:0.1\"/>";

        // 3. Output the SVG fragment (you could also add it to an SVGDocument)
        Console.WriteLine("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"10cm\" height=\"5cm\">");
        Console.WriteLine(rectSvg);
        Console.WriteLine("</svg>");
    }
}
