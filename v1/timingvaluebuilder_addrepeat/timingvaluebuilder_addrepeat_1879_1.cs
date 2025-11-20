using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build a repeat‑based timing value:
        //   wait for 3 repeats of the element with id="myRect",
        //   then add a 2‑second offset.
        string timing = new TimingValueBuilder()
                            .AddRepeat("myRect", 3, TimeSpan.FromSeconds(2))
                            .Build();

        Console.WriteLine($"Generated timing value: {timing}");

        // Use the timing value in an SVG animation:
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("id", "myRect");
        doc.Root.AppendChild(rect);

        var animate = doc.CreateElement("animate");
        animate.SetAttribute("attributeName", "opacity");
        animate.SetAttribute("from", "0");
        animate.SetAttribute("to", "1");
        animate.SetAttribute("dur", "1s");
        animate.SetAttribute("begin", timing);   // <-- our repeat‑based timing
        rect.AppendChild(animate);

        doc.Save("output.svg");
    }
}
