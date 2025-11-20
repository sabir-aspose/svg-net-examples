using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    // Callback that will be invoked for every mutation batch
    private static void OnMutations(IReadOnlyList<MutationRecord> records, MutationObserver observer)
    {
        foreach (var rec in records)
        {
            // We are only interested in character‑data mutations
            if (rec.Type == "characterData")
            {
                Console.WriteLine($"Text changed. Old value: \"{rec.OldValue}\"");
                Console.WriteLine($"New value: \"{((CharacterData)rec.Target).Data}\"");
            }
        }
    }

    static void Main()
    {
        // 1. Load a tiny SVG that contains a <text> element
        var svg = new SvgDocument();
        svg.RootElement.AppendChild(
            svg.CreateElement("text")
               .SetAttribute("x", "10")
               .SetAttribute("y", "20")
               .SetTextContent("Hello"));   // initial text node

        // 2. Grab the text node we want to observe
        var textNode = (CharacterData)svg.RootElement.FirstChild.FirstChild; // the Text node

        // 3. Create the observer with the callback defined above
        var observer = new MutationObserver(OnMutations);

        // 4. Configure what we want to observe
        var options = new MutationObserverInit
        {
            CharacterData = true,          // watch text changes
            CharacterDataOldValue = true   // include the old text in the record
        };

        // 5. Start observing the text node
        observer.Observe(textNode, options);

        // 6. Mutate the text – this will trigger the callback
        textNode.Data = "Hello, world!";

        // 7. Clean up
        observer.Disconnect();
    }
}
