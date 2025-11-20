using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build a timing value that starts when the element with id="myRect"
        // receives a "click" event, then adds a 0.5‑second offset.
        var timing = new TimingValueBuilder()
                         .AddEvent("myRect", "click", TimeSpan.FromSeconds(0.5))
                         .Build();

        // Create a simple SVG document with a rectangle and an animation.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("id", "myRect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        var anim = doc.CreateElement("animate");
        anim.SetAttribute("attributeName", "fill");
        anim.SetAttribute("from", "orange");
        anim.SetAttribute("to", "lightgreen");
        anim.SetAttribute("dur", "2s");
        // Use the timing string we built.
        anim.SetAttribute("begin", timing);
        rect.AppendChild(anim);

        // Save the SVG (or render it, etc.).
        doc.Save("event‑based‑animation.svg");
    }
}
