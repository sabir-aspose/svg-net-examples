using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document.
        var doc = new SVGDocument();

        // 2. Define a simple mask element with id="myMask".
        var mask = new SVGMaskElement(doc);
        mask.Id = "myMask";
        // (add a rectangle to the mask – just for illustration)
        var rect = new SVGRectElement(doc) { X = 0, Y = 0, Width = 100, Height = 100 };
        mask.AppendChild(rect);
        doc.RootElement.AppendChild(mask);

        // 3. Build a CSS mask string that points to the mask we just created.
        string cssMask = new MaskBuilder()
                            .MaskSourceId("myMask")          // <-- the API we are demonstrating
                            .Position(0, 0)                  // optional: set mask position
                            .BackgroundSize(100, 100, LengthType.Px) // optional: set size
                            .Build();

        // 4. Apply the CSS mask to another SVG element (e.g., a circle).
        var circle = new SVGCircleElement(doc)
        {
            Cx = 50,
            Cy = 50,
            R = 40,
            Style = $"mask: {cssMask}; fill: red;"
        };
        doc.RootElement.AppendChild(circle);

        // 5. Save the result (optional).
        doc.Save("MaskedCircle.svg");
        Console.WriteLine("SVG with mask saved. CSS mask string: " + cssMask);
    }
}
