using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builder extensions
using Aspose.Svg.Dom;              // SVG DOM classes
using Aspose.Svg.Rendering;        // for saving the document

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (800 × 200 px)
        var doc = new SvgDocument();
        doc.Width = new SvgLength(800);
        doc.Height = new SvgLength(200);

        // 2. Add a <text> element and set its presentation attributes
        doc.RootElement()
           .AddChild<SvgText>(new SvgText("Aspose.SVG"))
           .X(50)                                   // position
           .Y(120)
           .FontFamily("Arial")                    // font family
           .FontSize(48)                            // 48 px
           .FontWeight(FontWeight.Bold)            // bold
           .FontStretch(FontStretch.Condensed);    // ← the call we are demonstrating

        // 3. Save the SVG file
        doc.Save("font-stretch-example.svg");
        Console.WriteLine("SVG created.");
    }
}
