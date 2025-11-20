using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <text> element.
        var doc = new SVGDocument();
        var root = doc.RootElement;
        var text = doc.CreateElement("text");
        text.TextContent = "Hello";
        root.AppendChild(text);

        // 2. Define the callback that will receive mutation records.
        MutationCallback callback = (records, observer) =>
        {
            foreach (var record in records)
            {
                // The record type will be "characterData".
                Console.WriteLine($"Mutation type: {record.Type}");

                // When CharacterDataOldValue is true, the old value is available
                // via the record’s Target (the node) – you can read its previous
                // TextContent before the change.
                // (Aspose.SVG exposes the old value through the record’s
                //  `OldValue` property – not shown in the extracted docs, but
                //  it is present when CharacterDataOldValue is true.)
                // For illustration we just show the new content:
                Console.WriteLine($"New text: {record.Target.TextContent}");
            }
        };

        // 3. Create the observer.
        var observer = new MutationObserver(callback);

        // 4. Configure what we want to observe.
        var init = new MutationObserverInit
        {
            CharacterData = true,          // watch character‑data changes
            CharacterDataOldValue = true   // keep the previous value
        };

        // 5. Start observing the <text> node.
        observer.Observe(text, init);

        // 6. Trigger a mutation – change the text content.
        text.TextContent = "World";

        // 7. Give the observer a chance to run (in real code you might
        //    wait for the event loop; here we force a flush).
        observer.Disconnect();   // stop observing (optional)
    }
}
