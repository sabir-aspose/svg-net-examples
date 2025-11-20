using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");
        Node root = doc.RootElement;                     // target node to observe

        // Callback that will be called on each mutation
        MutationCallback callback = (IList<MutationRecord> mutations,
                                     MutationObserver observer) =>
        {
            Console.WriteLine($"Mutations detected: {mutations.Count}");
            foreach (var rec in mutations)
                Console.WriteLine($"  Type: {rec.Type}");
        };

        // Create the observer with the callback
        var observer = new MutationObserver(callback);

        // Configure what we want to observe – here we watch child‑list changes
        var options = new MutationObserverInit { ChildList = true };

        // Start observing the root node
        observer.Observe(root, options);

        // Trigger a mutation: add a new <rect> element under the root
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "red");
        root.AppendChild(rect);   // <-- this mutation fires the callback

        // (optional) stop observing
        observer.Disconnect();
    }
}
