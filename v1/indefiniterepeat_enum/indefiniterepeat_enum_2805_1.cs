using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Choose the indefinite repeat mode
        IndefiniteRepeat repeatMode = IndefiniteRepeat.Indefinite;

        // The enum value is an integer (0).  It can be written directly
        // to the SVG “repeatCount” attribute, which Aspose.SVG expects as a string.
        string repeatCountValue = ((int)repeatMode).ToString();   // "0"

        // -----------------------------------------------------------------
        // Build a very small SVG that contains a simple animation.
        // -----------------------------------------------------------------
        var doc = new SvgDocument();

        // <rect x="10" y="10" width="80" height="80" fill="red"/>
        var rect = new SvgRectElement(doc)
        {
            X = new SvgLength(10),
            Y = new SvgLength(10),
            Width = new SvgLength(80),
            Height = new SvgLength(80),
            Fill = new SvgPaint("red")
        };
        doc.RootElement.AppendChild(rect);

        // <animate attributeName="opacity" from="0" to="1" dur="2s" repeatCount="indefinite"/>
        var animate = new SvgAnimateElement(doc);
        animate.SetAttribute("attributeName", "opacity");
        animate.SetAttribute("from", "0");
        animate.SetAttribute("to", "1");
        animate.SetAttribute("dur", "2s");
        // Use the enum – the SVG spec treats the value "indefinite" as a keyword,
        // but Aspose.SVG also accepts the numeric form (0) that the enum provides.
        animate.SetAttribute("repeatCount", "indefinite");   // or repeatCountValue ("0")
        rect.AppendChild(animate);

        // Save the SVG file
        doc.Save("indefinite_repeat.svg");
        Console.WriteLine("SVG with indefinite animation saved.");
    }
}
