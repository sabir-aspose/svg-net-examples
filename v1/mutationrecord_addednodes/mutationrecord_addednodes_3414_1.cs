using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Create an observer that will be called on every mutation
        var observer = new MutationObserver((records, obs) =>
        {
            foreach (var record in records)
            {
                // ----> The property we are interested in
                NodeList added = record.AddedNodes;

                // Print information about the added nodes (if any)
                if (added.Count > 0)
                {
                    Console.WriteLine($"Mutation type: {record.Type}");
                    Console.WriteLine("Added nodes:");
                    foreach (Node node in added)
                    {
                        // `NodeName` is a common property of DOM nodes; using ToString() as a safe fallback
                        Console.WriteLine($" - {node.NodeName ?? node.ToString()}");
                    }
                }
            }
        });

        // Tell the observer which part of the DOM we want to watch
        observer.Observe(
            target: doc.RootElement,               // watch the <svg> element
            options: new MutationObserverInit
            {
                ChildList = true,                 // we are interested in added/removed child nodes
                Subtree   = true                  // watch the whole subtree
            });

        // ----> Perform a mutation that the observer will catch
        var newCircle = doc.CreateElement("circle");
        newCircle.SetAttribute("cx", "50");
        newCircle.SetAttribute("cy", "50");
        newCircle.SetAttribute("r",  "30");
        newCircle.SetAttribute("fill", "red");

        // Adding the new element triggers the callback
        doc.RootElement.AppendChild(newCircle);

        // Optional: force processing of pending mutations
        observer.TakeRecords();

        // Clean up
        observer.Disconnect();
    }
}
