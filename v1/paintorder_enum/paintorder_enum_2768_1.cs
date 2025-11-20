using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class PaintOrderDemo
{
    static void Main()
    {
        // 1️⃣ Create a simple SVG document.
        var doc = new SvgDocument();

        // 2️⃣ Add a rectangle (width=100, height=50) at (10,10).
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("stroke", "black");
        rect.SetAttribute("stroke-width", "3");

        // 3️⃣ Choose a non‑default paint order.
        //    Here we paint the stroke first, then the fill, and finally the markers.
        rect.SetAttribute("paint-order", PaintOrder.StrokeFillMarkers.ToString().ToLower());

        // 4️⃣ Append the rectangle to the document and save.
        doc.RootElement.AppendChild(rect);
        doc.Save("PaintOrderDemo.svg");
        Console.WriteLine("SVG saved – open PaintOrderDemo.svg to see the effect.");
    }
}
