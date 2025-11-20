using System;
using Aspose.Svg;                     // core namespace
using Aspose.Svg.Services;           // service interfaces

class Program
{
    static void Main()
    {
        // 1. Create a configuration that will hold all Aspose.SVG services.
        using var config = new Configuration();

        // 2. Retrieve the INetworkService from the configuration.
        INetworkService network = config.GetService<INetworkService>();
        if (network == null)
        {
            Console.WriteLine("Network service not available.");
            return;
        }

        // 3. Inspect the collection of MessageHandler objects that will run
        //    for every outgoing request (e.g., when an SVG references an external image).
        Console.WriteLine("Registered network message handlers:");
        foreach (var handler in network.MessageHandlers)
        {
            Console.WriteLine($"- {handler.GetType().FullName}");
        }

        // 4. (Optional) You could add your own handler here if you implement a
        //    class derived from MessageHandler, but the example only shows reading.
    }
}
