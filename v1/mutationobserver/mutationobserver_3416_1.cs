using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // The method that will be called whenever a mutation is observed.
    private static void OnMutated(IList<MutationRecord> mutations,
                                 MutationObserver observer)
    {
        foreach (var record in mutations)
        {
            Console.WriteLine($"Mutation type: {record.Type}");
            Console.WriteLine($"Changed attribute: {record.AttributeName}");
            Console.WriteLine($"Old value: {record.OldValue}");
        }
    }

    static void Main()
    {
        // 1. Load or create an SVG document and get a node to observe.
        // (Replace this with your actual SVG loading code.)
        SvgDocument doc = new SvgDocument();               // placeholder
        Node targetNode = doc.RootElement;                 // placeholder

        // 2. Create the observer and give it the callback.
        var observer = new MutationObserver(OnMutated);

        // 3. Configure what you want to watch.
        var options = new MutationObserverInit
        {
            Attributes = true,               // watch attribute changes
            AttributeOldValue = true,        // keep the old value
            // AttributeFilter = new List<string> { "fill", "stroke" } // optional
        };

        // 4. Start observing the node.
        observer.Observe(targetNode, options);

        // 5. Perform a mutation that matches the options.
        // (Replace with real DOM manipulation, e.g., targetNode.SetAttribute(...))
        // targetNode.SetAttribute("fill", "red");

        // 6. When you are done, stop observing.
        observer.Disconnect();
    }
}
