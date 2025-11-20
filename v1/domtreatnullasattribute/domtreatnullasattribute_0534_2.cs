using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;

// A custom SVG element that uses the attribute
public class MyRect : SvgRectElement
{
    // If Fill is left null, Aspose.SVG will treat it as "none"
    [DOMTreatNullAsAttribute(typeof(string), "none")]
    public string Fill { get; set; }
}

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SvgDocument();

        // Instantiate the custom rectangle
        var rect = new MyRect
        {
            X = 10,
            Y = 20,
            Width = 100,
            Height = 50,
            Fill = null          // <-- intentionally null
        };

        // Add the rectangle to the document
        doc.RootElement.AppendChild(rect);

        // Save the SVG – the <rect> will have fill="none"
        doc.Save("output.svg");

        Console.WriteLine("SVG saved. The rectangle's fill attribute was treated as \"none\".");
    }
}
