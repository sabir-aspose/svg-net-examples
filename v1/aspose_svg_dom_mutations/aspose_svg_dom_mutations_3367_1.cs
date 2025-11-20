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
        var root = doc.RootElement;                     // Node to observe

        // 1️⃣ Create the observer and define the callback
        var observer = new MutationObserver((records, obs) =>
        {
            foreach (var rec in records)
                Console.WriteLine($"Mutation type: {rec.Type}");
        });

        // 2️⃣ Start observing the root element (default options – all mutation types)
        observer.Observe(root);

        // 3️⃣ Perform a DOM change – change an attribute
        root.SetAttribute("width", "200");   // this triggers the callback

        // 4️⃣ Clean‑up
        observer.Disconnect();
    }
}
