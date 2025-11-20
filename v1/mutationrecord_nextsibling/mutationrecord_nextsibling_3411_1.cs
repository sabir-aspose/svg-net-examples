using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that receives the mutation records
    private static void OnMutated(IList<MutationRecord> records, MutationObserver observer)
    {
        foreach (var record in records)
        {
            // We are interested only in child‑list mutations
            if (record.Type == "childList")
            {
                // The node that was added (or removed)
                Node changedNode = record.AddedNodes.Count > 0
                                    ? record.AddedNodes[0]
                                    : record.RemovedNodes[0];

                // The sibling that follows the changed node after the mutation
                Node next = record.NextSibling;

                Console.WriteLine($"Changed node: <{changedNode.NodeName}>");
                Console.WriteLine(next != null
                    ? $"Next sibling after mutation: <{next.NodeName}>"
                    : "No next sibling (null)");
            }
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // Create an observer and register the callback
        var observer = new MutationObserver(OnMutated);

        // Observe child‑list changes on the root element
        observer.Observe(root, new MutationObserverInit { ChildList = true });

        // ---- Perform a DOM mutation ----
        // Create a new <rect> element and insert it before an existing <circle>
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "50");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "red");

        // Add a <circle> first so we have a sibling to compare with
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("r", "20");
        circle.SetAttribute("fill", "blue");
        root.AppendChild(circle);                 // first child

        // Insert the rectangle before the circle
        root.InsertBefore(rect, circle);          // mutation triggers the callback

        // Flush pending mutations (optional, forces the callback now)
        var pending = observer.TakeRecords();     // clears the queue
        OnMutated(pending, observer);
    }
}
