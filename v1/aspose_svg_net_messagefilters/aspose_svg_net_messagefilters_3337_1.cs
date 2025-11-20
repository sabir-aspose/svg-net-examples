using System;
using System.Collections.ObjectModel;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Net;                // Networking types
using Aspose.Svg.Net.MessageFilters; // Filter abstractions

// 1. Custom filter – accepts only http/https URIs
class HttpSchemeFilter : MessageFilter
{
    public override bool Match(INetworkOperationContext context)
    {
        // The context provides the request URI (as a string)
        // – we only need to check its scheme.
        var uri = new Uri(context.RequestUri);
        return uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) ||
               uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase);
    }
}

// 2. Custom handler – writes the requested URI to the console
class ConsoleLoggingHandler : MessageHandler
{
    // The handler automatically gets a Filters collection we can fill.
    public ConsoleLoggingHandler()
    {
        // Attach our filter to this handler
        Filters.Add(new HttpSchemeFilter());
    }

    public override void Invoke(INetworkOperationContext context)
    {
        Console.WriteLine($"[Handler] Requesting resource: {context.RequestUri}");
        // Let the default processing continue (no custom response needed)
        // By not setting context.Response, the engine will fetch the resource normally.
    }
}

class Program
{
    static void Main()
    {
        // 3. Register the handler in the global collection
        var handlers = new MessageHandlerCollection();
        handlers.Add(new ConsoleLoggingHandler());

        // Attach the collection to the SVG loading options
        var loadOptions = new SvgLoadOptions
        {
            // The networking subsystem will use the supplied handlers
            MessageHandlers = handlers
        };

        // 4. Load an SVG that references an external image (or any external resource)
        var svgDoc = new SvgDocument(loadOptions);
        svgDoc.Load("sample-with-external-image.svg");

        // The console will show a line for each http/https resource requested
    }
}
