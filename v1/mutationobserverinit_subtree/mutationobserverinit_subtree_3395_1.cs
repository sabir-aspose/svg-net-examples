using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");
        Node root = doc.RootElement;               // the node we will observe

        // 1️⃣ Callback that receives the mutation records
        MutationCallback callback = (records, observer) =>
        {
            foreach (var rec in records)
                Console.WriteLine($"Mutation type: {rec.Type}");
        };

        // 2️⃣ Create the observer with the callback
        var observer = new MutationObserver(callback);

        // 3️⃣ Configure the options – enable Subtree
        var options = new MutationObserverInit
        {
            Subtree = true          // watch the whole subtree of 'root'
        };

        // 4️⃣ Start observing the root element (the options are applied internally)
        observer.Observe(root, options);

        // 5️⃣ Trigger a mutation somewhere inside the subtree
        //    (e.g., add a new <circle> element)
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "20");
        root.AppendChild(circle);   // this change is reported because Subtree = true

        // Keep the console open long enough to see the callback output
        Console.ReadKey();

        // Optional: stop observing
        observer.Disconnect();
    }
}
