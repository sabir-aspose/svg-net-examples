using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the Overflow enum

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SVGDocument();

        // 2️⃣ Create a <svg> root element with a fixed size
        var root = doc.RootElement;
        root.Width = new SVGLength(200);
        root.Height = new SVGLength(200);

        // 3️⃣ Set overflow behaviour – hide anything that exceeds the 200×200 box
        root.Overflow = Overflow.Hidden;   // ← the enum we are demonstrating

        // 4️⃣ Add a large circle that would normally spill out of the view box
        var circle = new SVGCircleElement
        {
            Cx = new SVGLength(100),
            Cy = new SVGLength(100),
            R  = new SVGLength(150),   // radius larger than the viewport
            Fill = new SVGPaint("red")
        };
        root.AppendChild(circle);

        // 5️⃣ Save the result – you will see only the part of the circle that fits
        doc.Save("overflow-hidden.svg");
        Console.WriteLine("SVG saved – overflow set to Hidden.");
    }
}
