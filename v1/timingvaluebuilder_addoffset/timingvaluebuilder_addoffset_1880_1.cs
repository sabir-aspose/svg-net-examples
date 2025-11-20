using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new builder
        var timingBuilder = new TimingValueBuilder();

        // Add a 2‑second offset to the timing value
        timingBuilder.AddOffset(TimeSpan.FromSeconds(2));

        // You can chain other calls if needed, e.g.:
        // timingBuilder.AddIndefinite().AddOffset(TimeSpan.FromMilliseconds(500));

        // Build the final timing string
        string timingValue = timingBuilder.Build();

        // Output: "2s"
        Console.WriteLine($"Timing value for SVG animation: {timingValue}");

        // Example of using the value in an SVG animation element
        var doc = new SvgDocument();
        var rect = doc.CreateElement<SvgRectElement>();
        rect.Width = new SvgLength(100);
        rect.Height = new SvgLength(100);
        rect.Fill = new SvgPaintServer("blue");
        doc.Root.AppendChild(rect);

        var animate = doc.CreateElement<SvgAnimateElement>();
        animate.AttributeName = "fill";
        animate.From = "blue";
        animate.To = "red";
        animate.Dur = new SvgLength("3s");
        animate.Begin = timingValue;          // <-- the offset we built
        rect.AppendChild(animate);

        // Save the SVG (optional)
        doc.Save("offset-animation.svg");
    }
}
