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
        var root = doc.RootElement;                     // <svg> element

        // Create a MutationObserver with a dummy callback (we will pull records manually)
        MutationObserver observer = new MutationObserver((records, obs) => { });

        // Observe attribute changes on the root element
        observer.Observe(root, new MutationObserverInit { Attributes = true });

        // Trigger a mutation – change an attribute
        root.SetAttribute("width", "200");

        // Pull the pending records and empty the queue
        IList<MutationRecord> records = observer.TakeRecords();

        // Show what was recorded
        foreach (var rec in records)
        {
            Console.WriteLine($"Type: {rec.Type}");
            Console.WriteLine($"Target node: {rec.Target.NodeName}");
            Console.WriteLine($"Attribute changed: {rec.AttributeName}");
            Console.WriteLine($"Old value: {rec.OldValue}");
            Console.WriteLine();
        }

        // Disconnect the observer when finished
        observer.Disconnect();
    }
}
