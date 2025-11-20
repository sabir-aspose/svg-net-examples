using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document.
        var svg = new SvgDocument();
        svg.LoadSvg(@"example.svg");          // assume the file exists

        // 2. Create a MutationObserver with a callback that prints the namespace.
        var observer = new MutationObserver(records =>
        {
            foreach (MutationRecord rec in records)
            {
                // We are only interested in attribute mutations.
                if (rec.Type == "attributes")
                {
                    Console.WriteLine($"Target element: {rec.Target.NodeName}");
                    Console.WriteLine($"Changed attribute: {rec.AttributeName}");
                    Console.WriteLine($"Namespace URI   : {rec.AttributeNamespace ?? "(none)"}");
                    Console.WriteLine($"Old value       : {rec.OldValue}");
                    Console.WriteLine(new string('-', 40));
                }
            }
        });

        // 3. Configure what we want to observe.
        var init = new MutationObserverInit
        {
            Attributes = true,          // watch attribute changes
            AttributeOldValue = true   // request the previous value
        };

        // 4. Start observing the root <svg> element (or any specific element).
        observer.Observe(svg.RootElement, init);

        // 5. Cause an attribute mutation – change the fill colour of a <rect>.
        var rect = (SvgElement)svg.RootElement.GetElementsByTagName("rect")[0];
        rect.SetAttribute("fill", "#ff0000");   // this triggers the observer

        // 6. Give the observer a chance to process (in real code you might wait or flush).
        observer.TakeRecords(); // optional – forces processing of pending records
    }
}
