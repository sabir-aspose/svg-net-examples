using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that receives the mutation records
    private static void OnMutated(IReadOnlyList<MutationRecord> records,
                                 MutationObserver observer)
    {
        foreach (var rec in records)
        {
            Console.WriteLine(
                $"Attribute changed: {rec.AttributeName}, old value: {rec.OldValue}");
        }
    }

    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;

        // 1️⃣ Build the observer options
        var options = new MutationObserverInit
        {
            // Observe attribute changes
            Attributes = true,

            // Only watch the "fill" and "stroke" attributes
            AttributeFilter = new List<string> { "fill", "stroke" },

            // Also request the previous value of the attribute
            AttributeOldValue = true
        };

        // 2️⃣ Create the observer with the callback
        var observer = new MutationObserver(OnMutated);

        // 3️⃣ Start observing the <rect> element
        observer.Observe(rect, options);

        // 4️⃣ Trigger a mutation (only "fill" will be reported)
        rect.SetAttribute("fill", "red");      // <-- reported
        rect.SetAttribute("width", "200");    // <-- ignored because not in filter
        rect.SetAttribute("stroke", "blue");  // <-- reported

        // Give the observer a chance to run (in real code you would wait or
        // keep the application alive)
        System.Threading.Thread.Sleep(100);
        observer.Disconnect();
    }
}
