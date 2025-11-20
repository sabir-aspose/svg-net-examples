using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Create a MutationObserverInit instance and set a couple of options
        var init = new MutationObserverInit
        {
            ChildList = true,          // observe changes to child nodes
            // you could set other options here (e.g., AttributeFilter, CharacterDataOldValue, …)
        };

        // 2. The collection now contains one key/value pair (ChildList)
        Console.WriteLine($"Option count after setting ChildList: {init.Count}");

        // 3. Add another option to see the count increase
        init.AttributeFilter = new string[] { "fill", "stroke" };
        Console.WriteLine($"Option count after adding AttributeFilter: {init.Count}");

        // 4. Show that the collection is mutable (IsReadOnly = false)
        Console.WriteLine($"Is the init collection read‑only? {init.IsReadOnly}");

        // 5. Use the init object when creating a MutationObserver (callback omitted for brevity)
        MutationCallback callback = (mutations, observer) => { /* handle mutations */ };
        var observer = new MutationObserver(callback);
        // Assume we have an SVG document loaded (doc) and want to observe its root node:
        // observer.Observe(doc.RootNode, init);
    }
}
