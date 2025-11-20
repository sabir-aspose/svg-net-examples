using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (any SVG will do)
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        doc.RootElement.AppendChild(rect);

        // 2. Create the observer callback
        MutationCallback callback = (IList<MutationRecord> mutations,
                                     MutationObserver observer) =>
        {
            foreach (var m in mutations)
                Console.WriteLine($"Mutation type: {m.Type}");
        };

        // 3. Create the observer
        var observer = new MutationObserver(callback);

        // 4. Prepare the options collection
        var options = new MutationObserverInit
        {
            // we want to watch attribute changes on the rectangle
            Attributes = true,
            AttributeOldValue = true
        };

        // 5. Check whether the options collection is mutable
        Console.WriteLine($"IsReadOnly before Observe: {options.IsReadOnly}");

        // 6. Start observing the rectangle
        observer.Observe(rect, options);

        // 7. Change an attribute – this will trigger the callback
        rect.SetAttribute("fill", "red");

        // 8. Disconnect when done
        observer.Disconnect();
    }
}
