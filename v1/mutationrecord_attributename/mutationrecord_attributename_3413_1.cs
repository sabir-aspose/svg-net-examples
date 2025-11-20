using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(rect);

        // Configure the observer to watch attribute changes
        var init = new MutationObserverInit
        {
            Attributes = true,          // watch attribute mutations
            AttributeOldValue = true   // request the previous value
        };

        // Create the observer and define the callback
        var observer = new MutationObserver(records =>
        {
            foreach (var rec in records)
            {
                // rec.Type will be "attributes"
                Console.WriteLine($"Element <{rec.Target.NodeName}> changed attribute:");
                Console.WriteLine($"  Name   : {rec.AttributeName}");
                Console.WriteLine($"  OldVal : {rec.OldValue}");
                Console.WriteLine($"  NewVal : {(rec.Target as Element).GetAttribute(rec.AttributeName)}");
            }
        });

        // Start observing the rectangle element
        observer.Observe(rect, init);

        // Trigger an attribute change
        rect.SetAttribute("fill", "blue");   // <-- mutation we will see

        // Give the observer a chance to fire (in real code you might wait or flush)
        observer.TakeRecords(); // optional, forces processing
    }
}
