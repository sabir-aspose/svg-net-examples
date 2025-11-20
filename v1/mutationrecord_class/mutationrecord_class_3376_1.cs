using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document.
        var doc = new SvgDocument("sample.svg");
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];   // element to observe

        // Create an observer with a callback that just stores the records.
        IList<MutationRecord> pendingRecords = null;
        var observer = new MutationObserver((records, obs) => pendingRecords = records);

        // Start observing attribute changes on the rectangle.
        observer.Observe(rect, new MutationObserverInit { Attributes = true });

        // Trigger a mutation – change the fill colour.
        rect.SetAttribute("fill", "red");

        // Retrieve the records that were queued.
        IList<MutationRecord> records = observer.TakeRecords();

        foreach (var rec in records)
        {
            Console.WriteLine($"Type: {rec.Type}");
            Console.WriteLine($"Target node: {rec.Target.NodeName}");
            Console.WriteLine($"Changed attribute: {rec.AttributeName}");
            Console.WriteLine($"Old value: {rec.OldValue}");
        }
    }
}
