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
        var doc = new SVGDocument("sample.svg");
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];   // any element to watch

        // 1️⃣ Define the callback that will receive mutation records
        MutationCallback callback = (IList<MutationRecord> mutations, MutationObserver obs) =>
        {
            foreach (var rec in mutations)
                Console.WriteLine($"Attribute '{rec.AttributeName}' changed from '{rec.OldValue}' to '{rec.NewValue}'.");
        };

        // 2️⃣ Create the observer with the callback
        var observer = new MutationObserver(callback);

        // 3️⃣ Configure what we want to observe
        var init = new MutationObserverInit
        {
            Attributes = true,                     // watch attribute changes
            AttributeOldValue = true,              // keep the old value
            AttributeFilter = new List<string> { "fill" } // only the “fill” attribute
        };

        // 4️⃣ Start observing the element (the overload that accepts the options is implied)
        observer.Observe(rect, init);

        // 5️⃣ Trigger a mutation – change the “fill” attribute
        rect.SetAttribute("fill", "red");

        // Give the observer a chance to fire (in real code you might wait or process later)
        observer.Disconnect();   // stop observing when done
    }
}
