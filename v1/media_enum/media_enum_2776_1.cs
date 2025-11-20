using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains Media and Dur enums
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var svgDocument = new SvgDocument();

        // 2️⃣ Add a rectangle that will be animated
        var rect = new SvgRectElement
        {
            X = new SvgLength(10),
            Y = new SvgLength(10),
            Width = new SvgLength(100),
            Height = new SvgLength(100),
            Fill = new SvgPaint("red")
        };
        svgDocument.RootElement.AppendChild(rect);

        // 3️⃣ Create an <animate> element that changes the rectangle’s fill colour.
        //    The duration is tied to the media timing by using Media enum.
        var animate = new SvgAnimateElement
        {
            AttributeName = "fill",
            From = "red",
            To = "blue",
            // Use the Media enum – the animation runs as long as the media runs
            Dur = Media.Media,                 // <-- Media enum usage
            RepeatCount = "indefinite"
        };
        rect.AppendChild(animate);

        // 4️⃣ Save the SVG (you could also render it later)
        svgDocument.Save("media‑timed‑animation.svg");
        Console.WriteLine("SVG file created.");
    }
}
