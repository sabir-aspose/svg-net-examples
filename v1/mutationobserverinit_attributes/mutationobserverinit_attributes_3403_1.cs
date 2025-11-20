using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that the observer will invoke
    private static void OnMutation(MutationRecord[] records, MutationObserver observer)
    {
        foreach (var rec in records)
        {
            // We are only interested in attribute mutations
            if (rec.Type == "attributes")
            {
                Console.WriteLine($"Attribute changed: {rec.AttributeName}");
                Console.WriteLine($"Old value: {rec.OldValue}");
                Console.WriteLine($"New value: {rec.Target.GetAttribute(rec.AttributeName)}");
            }
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("example.svg");
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;

        // 1️⃣ Create the observer with the callback
        var observer = new MutationObserver(OnMutation);

        // 2️⃣ Build the options – ask for attribute changes and the old value
        var options = new MutationObserverInit
        {
            Attributes = true,          // <-- watch attribute mutations
            AttributeOldValue = true   // <-- include previous value in the record
        };

        // 3️⃣ Start observing the <rect> element (standard DOM API)
        //    The Observe method is part of the MutationObserver API (not shown in the excerpt).
        observer.Observe(rect, options);

        // 4️⃣ Trigger an attribute change
        rect.SetAttribute("fill", "red");   // <-- this will fire the callback

        // Keep the console open
        Console.ReadLine();

        // Optional: stop observing
        observer.Disconnect();
    }
}
