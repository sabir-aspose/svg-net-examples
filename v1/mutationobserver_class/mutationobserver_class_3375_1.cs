using System;
using System.Collections.Generic;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                // Node, Document, etc.
using Aspose.Svg.Dom.Mutations;      // MutationObserver, MutationCallback, MutationRecord

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file if needed)
        var doc = new Document("example.svg");
        Node root = doc.RootElement;               // Node we want to watch

        // 1️⃣ Create the observer and define the callback
        MutationObserver observer = new MutationObserver(
            (IList<MutationRecord> mutations, MutationObserver obs) =>
            {
                foreach (var rec in mutations)
                {
                    Console.WriteLine($"Mutation type: {rec.Type}");
                    if (rec.AddedNodes.Count > 0)
                        Console.WriteLine($"  Added node: {rec.AddedNodes[0].NodeName}");
                    if (rec.AttributeName != null)
                        Console.WriteLine($"  Changed attribute: {rec.AttributeName}");
                }
            });

        // 2️⃣ Start observing the root node (default options – all mutation types)
        observer.Observe(root);

        // 3️⃣ Perform a mutation that will be reported
        //    (add a new <circle> element under the root)
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        root.AppendChild(circle);   // <-- this triggers the callback

        // 4️⃣ When you no longer need notifications
        observer.Disconnect();
    }
}
