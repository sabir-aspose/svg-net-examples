using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // The callback that receives mutation records
    private static void OnMutated(MutationRecord[] records, MutationObserver observer)
    {
        foreach (var rec in records)
        {
            Console.WriteLine($"ChildList change on node: {rec.Target.NodeName}");
            Console.WriteLine($"Added nodes : {rec.AddedNodes.Count}");
            Console.WriteLine($"Removed nodes: {rec.RemovedNodes.Count}");
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // Create the observer and give it the callback
        var observer = new MutationObserver(OnMutated);

        // Configure the options – we only care about child‑list mutations
        var options = new MutationObserverInit
        {
            ChildList = true          // <-- watch additions/removals of children
        };

        // Start observing the <svg> element
        observer.Observe(root, options);   // overload with options is part of the API

        // ---- trigger a mutation -------------------------------------------------
        // Create a new <circle> element and append it to the SVG root
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        root.AppendChild(circle);          // <-- this change fires the callback

        // Give the observer a moment to process (in real code you might wait or
        // run a message loop). Here we just force a flush.
        observer.Disconnect();             // stop observing
    }
}
