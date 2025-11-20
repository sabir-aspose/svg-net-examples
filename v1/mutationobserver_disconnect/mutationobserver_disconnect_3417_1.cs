using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

// Load an SVG document
SvgDocument doc = new SvgDocument("input.svg");

// Create a mutation observer
MutationObserver observer = new MutationObserver((records, obs) =>
{
    foreach (var record in records)
    {
        // Handle mutation records (e.g., added/removed nodes)
        System.Console.WriteLine($"Mutation type: {record.Type}");
    }
});

// Start observing the document root for child list changes
observer.Observe(doc.RootElement, new MutationObserverInit
{
    ChildList = true,
    Subtree   = true
});

// ... make some DOM changes ...

// When you no longer need notifications, disconnect the observer
observer.Disconnect();
