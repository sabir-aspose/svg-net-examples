using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document
        var svg = new SVGDocument();
        svg.LoadXml(@"
            <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                <rect id='r1' x='10' y='10' width='50' height='50' fill='red'/>
                <circle id='c1' cx='100' cy='100' r='30' fill='green'/>
            </svg>");

        // 2. Create a MutationObserver with a callback
        var observer = new MutationObserver((IList<MutationRecord> records, MutationObserver obs) =>
        {
            foreach (var record in records)
            {
                // 3. Check the RemovedNodes list
                var removed = record.RemovedNodes;
                if (removed != null && removed.Length > 0)
                {
                    Console.WriteLine($"Mutation type: {record.Type}");
                    foreach (Node node in removed)
                    {
                        // Print the ID attribute of each removed node (if any)
                        var id = node.GetAttribute("id");
                        Console.WriteLine($"  Removed node id = {id}");
                    }
                }
            }
        });

        // 4. Start observing the root <svg> element for child‑list changes
        observer.Observe(svg.Root, new MutationObserverInit { ChildList = true });

        // 5. Remove the <rect> element – this will generate a MutationRecord
        var rect = svg.Root.GetElementById("r1");
        svg.Root.RemoveChild(rect);   // removal triggers the observer

        // Give the observer a chance to run (in real code you might wait or process async)
        observer.TakeRecords(); // optional – clears the queue if you need it later
        observer.Disconnect();  // stop observing
    }
}
