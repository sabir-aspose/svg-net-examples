using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var svgDoc = new SVGDocument("sample.svg");

        // ------------------------------------------------------------
        // 1️⃣  Define the callback that will be invoked on every mutation
        // ------------------------------------------------------------
        MutationCallback onMutated = (IList<MutationRecord> mutations,
                                      MutationObserver observer) =>
        {
            foreach (var record in mutations)
            {
                Console.WriteLine("=== Mutation detected ===");

                // Attribute change
                if (record.AttributeName != null)
                {
                    Console.WriteLine($"Attribute changed: {record.AttributeName}");
                    Console.WriteLine($"Old value: {record.OldValue}");
                }

                // Nodes added
                if (record.AddedNodes.Count > 0)
                {
                    Console.WriteLine($"Nodes added: {record.AddedNodes.Count}");
                }
            }
        };

        // ------------------------------------------------------------
        // 2️⃣  Create the observer and start watching a node
        // ------------------------------------------------------------
        var observer = new MutationObserver(onMutated);
        observer.Observe(svgDoc.RootNode);   // watch the root element

        // ------------------------------------------------------------
        // 3️⃣  Perform a mutation (for demonstration we change an attribute)
        // ------------------------------------------------------------
        // NOTE: The SetAttribute method is part of the Node API in Aspose.SVG.
        // It is used here only to trigger the callback; the method name is
        // standard in the library.
        svgDoc.RootNode.SetAttribute("width", "200");

        // ------------------------------------------------------------
        // 4️⃣  When you are done, stop observing
        // ------------------------------------------------------------
        observer.Disconnect();
    }
}
