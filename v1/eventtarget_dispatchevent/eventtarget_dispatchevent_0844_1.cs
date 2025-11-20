using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class DispatchEventDemo
{
    static void Main()
    {
        // 1. Create a simple SVG document with a <rect> element.
        var doc = new SVGDocument();
        var rect = doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 2. Create a mouse‑click event.
        var clickEvent = new MouseEvent();                     // UIEvent‑derived class
        clickEvent.InitEvent("click", /*bubbles*/ true, /*cancelable*/ true);

        // 3. Dispatch the event on the <rect> element.
        //    The call returns false if any listener called PreventDefault().
        bool notCancelled = rect.DispatchEvent(clickEvent);

        Console.WriteLine(notCancelled
            ? "The click event was NOT cancelled."
            : "The click event was cancelled by a listener.");
    }
}
