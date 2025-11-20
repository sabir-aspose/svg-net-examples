using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a tiny SVG document with a <rect> inside the root <svg>.
        var doc  = new SVGDocument();
        var svg  = doc.RootElement;                     // <svg>
        var rect = doc.CreateElement("rect");           // <rect>
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");
        svg.AppendChild(rect);

        // 2️⃣ Attach the same handler to both the rect (the real target)
        //    and the ancestor svg (will be hit during bubbling).
        rect.AddEventListener("click", OnClick, false);
        svg.AddEventListener("click",  OnClick, false);

        // 3️⃣ Fire a synthetic click on the rect.
        var click = doc.CreateEvent("MouseEvent") as Event;
        click.InitEvent("click", true, true);   // bubbles = true
        rect.DispatchEvent(click);
    }

    // 4️⃣ Event handler that prints both properties.
    private static void OnClick(Event ev)
    {
        // The element where the click originally occurred.
        Console.WriteLine($"Target        : {ev.Target.GetType().Name}");

        // The element whose listener is currently running (svg → rect → svg …).
        Console.WriteLine($"CurrentTarget : {ev.CurrentTarget.GetType().Name}");
        Console.WriteLine();
    }
}
