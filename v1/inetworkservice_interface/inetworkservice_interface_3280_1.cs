using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Services;            // Contains INetworkService

class Program
{
    static void Main()
    {
        // 1. Create a configuration (or use the default one)
        var config = new Configuration();

        // 2. Retrieve the network service from the configuration
        INetworkService network = config.GetService<INetworkService>();

        // 3. Show how many message handlers are registered
        Console.WriteLine($"Handlers count: {network.MessageHandlers.Count}");

        // 4. (Optional) Replace the URL resolver with a custom one
        //    Here we just assign null for demonstration – in real code you would
        //    provide an implementation of IUrlResolver.
        network.UrlResolver = null;

        // 5. Use the configuration for further SVG work (e.g., load a document)
        var doc = new Document("example.svg", config);
        Console.WriteLine("SVG document loaded using the custom network service.");
    }
}
