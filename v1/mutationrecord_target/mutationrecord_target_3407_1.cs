using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        doc.RootElement.AppendChild(rect);

        // Create a MutationObserver that prints the target node of each mutation
        MutationCallback callback = (IList<MutationRecord> mutations,
                                     MutationObserver observer) =>
        {
            foreach (var record in mutations)
            {
                Console.WriteLine(
                    $"Mutation type: {record.Type}, " +
                    $"target node: <{record.Target.NodeName}>");
            }
        };

        var observer = new MutationObserver(callback);

        // Observe attribute changes on the rectangle element
        observer.Observe(rect, new MutationObserverInit
        {
            Attributes = true,          // watch attribute mutations
            AttributeOldValue = true    // request old value (optional)
        });

        // Trigger a mutation – change an attribute
        rect.SetAttribute("fill", "red");

        // Flush pending mutations so the callback runs immediately
        observer.TakeRecords();   // forces processing of the queue
    }
}
