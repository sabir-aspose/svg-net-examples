using System;
using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Drawing;             // ISolidBrush, IBrush

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SvgDocument("sample.svg");

        // 2. Get the first drawable element (e.g., a <rect> with a solid fill)
        var element = doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the brush that fills the element.
        //    The method that returns the brush is assumed to give an IBrush.
        IBrush brush = element.GetFillBrush();   // placeholder for the real API

        // 4. If the brush is a solid‑colour brush, read its colour.
        if (brush is ISolidBrush solidBrush)
        {
            Color fillColor = solidBrush.Color;
            Console.WriteLine($"Solid fill colour: {fillColor}");
        }
        else
        {
            Console.WriteLine("The fill is not a solid colour.");
        }

        // (optional) Dispose the document when finished
        doc.Dispose();
    }
}
