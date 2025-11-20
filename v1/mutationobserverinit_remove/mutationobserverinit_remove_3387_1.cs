using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg>
        var rect = doc.CreateElement("rect");           // <rect>
        root.AppendChild(rect);

        // 2. Build the observer options.
        var options = new MutationObserverInit();
        // add two options – they are stored as key/value pairs
        options.Add("attributes", true);
        options.Add("childList", true);

        // 3. Remove the "childList" option – we only want attribute changes.
        bool removed = options.Remove("childList");
        Console.WriteLine($"\"childList\" removed: {removed}");

        // 4. Create the observer with a callback that prints removed nodes.
        var observer = new MutationObserver((records, obs) =>
        {
            foreach (MutationRecord rec in records)
            {
                // For this example we are only interested in attribute changes,
                // but we also show how to access removed nodes if they existed.
                if (rec.RemovedNodes.Length > 0)
                {
                    Console.WriteLine("Nodes removed:");
                    foreach (Node n in rec.RemovedNodes)
                        Console.WriteLine($"  {n.NodeName}");
                }
            }
        });

        // 5. Start observing the rectangle element with the prepared options.
        observer.Observe(rect, options);

        // 6. Trigger a mutation – change an attribute.
        rect.SetAttribute("fill", "red");

        // 7. Give the observer a chance to run (in real code you would wait
        //    for the event loop; here we call Disconnect immediately for demo).
        observer.Disconnect();
    }
}
