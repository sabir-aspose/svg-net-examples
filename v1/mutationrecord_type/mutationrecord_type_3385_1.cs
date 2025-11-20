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
        var root = doc.RootElement;
        root.SetAttribute("width", "100");
        root.SetAttribute("height", "100");

        // Create an observer that prints the mutation type
        MutationObserver observer = new MutationObserver((IList<MutationRecord> records, MutationObserver obs) =>
        {
            foreach (var rec in records)
                Console.WriteLine($"Mutation type: {rec.Type}");
        });

        // Observe attribute changes on the root element
        observer.Observe(root, new MutationObserverInit { Attributes = true });

        // Trigger an attribute mutation
        root.SetAttribute("fill", "red");   // <-- this will fire the callback

        // Flush pending records (optional, just to show TakeRecords usage)
        var pending = observer.TakeRecords();
        foreach (var r in pending)
            Console.WriteLine($"[TakeRecords] Type: {r.Type}");
    }
}
