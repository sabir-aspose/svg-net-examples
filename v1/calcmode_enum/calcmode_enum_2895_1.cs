using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a red circle (radius 20) at (30,50).
        var circle = new SvgCircleElement
        {
            Cx = new SvgLength(30),
            Cy = new SvgLength(50),
            R  = new SvgLength(20),
            Fill = new SvgPaint("red")
        };
        doc.RootElement.AppendChild(circle);

        // 3. Create an <animate> element that changes the 'cx' attribute.
        var animate = new SvgAnimateElement
        {
            AttributeName = "cx",
            From = "30",
            To   = "200",
            Dur  = "4s",
            RepeatCount = "indefinite",
            // <-- the CalcMode we are demonstrating
            CalcMode = CalcMode.Linear
        };
        circle.AppendChild(animate);

        // 4. Save the SVG to a file.
        doc.Save("linear-animation.svg");
        Console.WriteLine("SVG saved – open linear‑animation.svg in a browser to see the animation.");
    }
}
