using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with two rectangles.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        var rect1 = doc.CreateElement("rect");
        rect1.SetAttribute("x", "10");
        rect1.SetAttribute("y", "10");
        rect1.SetAttribute("width", "30");
        rect1.SetAttribute("height", "30");
        root.AppendChild(rect1);               // first child

        var rect2 = doc.CreateElement("rect");
        rect2.SetAttribute("x", "50");
        rect2.SetAttribute("y", "10");
        rect2.SetAttribute("width", "30");
        rect2.SetAttribute("height", "30");
        root.AppendChild(rect2);               // second child

        // 2. Set up a MutationObserver.
        var observer = new MutationObserver((IList<MutationRecord> records, MutationObserver obs) =>
        {
            foreach (var rec in records)
            {
                // The node that was just added.
                var added = rec.AddedNodes?.Item(0);
                // The sibling that was before the added node (if any).
                var prev = rec.PreviousSibling;

                Console.WriteLine($"Added node: {added?.NodeName}");
                Console.WriteLine(prev != null
                    ? $"Previous sibling: {prev.NodeName}"
                    : "Previous sibling: null");
            }
        });

        // 3. Start observing the root element for child‑list changes.
        // (Observe method is part of the API – it is mentioned in the documentation.)
        observer.Observe(root, new MutationObserverInit { ChildList = true });

        // 4. Insert a new circle **between** rect1 and rect2.
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "30");
        circle.SetAttribute("cy", "30");
        circle.SetAttribute("r", "10");
        root.InsertBefore(circle, rect2);   // mutation triggers the callback

        // 5. (Optional) Retrieve any pending records manually.
        IList<MutationRecord> pending = observer.TakeRecords();
        foreach (var rec in pending)
        {
            var prev = rec.PreviousSibling;
            Console.WriteLine($"[TakeRecords] Previous sibling: {prev?.NodeName ?? "null"}");
        }

        // Clean up.
        observer.Disconnect();
    }
}
