using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an options object and set a couple of flags
        var init = new MutationObserverInit
        {
            Attributes = true,
            AttributeOldValue = true
        };

        // 2️⃣ At this point the collection contains the two entries above
        Console.WriteLine($"Before Clear – Count: {init.Count}");

        // 3️⃣ Remove all entries – the object goes back to its default (empty) state
        init.Clear();

        Console.WriteLine($"After Clear – Count: {init.Count}");

        // 4️⃣ Use the (now empty) options when observing a node
        var observer = new MutationObserver((records, obs) =>
        {
            // callback – not reached in this tiny demo
        });

        // Assume we have an SVG document and a node to watch
        var doc = new SvgDocument();
        var root = doc.RootElement;               // <svg> element
        observer.Observe(root, init);             // observe with cleared options
    }
}
