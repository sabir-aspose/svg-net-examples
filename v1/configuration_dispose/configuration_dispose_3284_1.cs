using System;
using Aspose.Svg;          // Namespace that contains Configuration

class Program
{
    static void Main()
    {
        // Create a configuration instance.
        // (You can set configuration options here if needed – not shown because
        //  the API reference only guarantees the existence of Dispose.)
        Configuration cfg = new Configuration();

        // Use the configuration for some work – for demo we just print its type.
        Console.WriteLine($"Configuration created: {cfg.GetType().Name}");

        // When finished, release unmanaged resources.
        cfg.Dispose();               // explicit call

        // -------------------------------------------------
        // The same pattern using a using‑statement (recommended):
        // -------------------------------------------------
        using (Configuration cfg2 = new Configuration())
        {
            Console.WriteLine($"Using block: {cfg2.GetType().Name}");
            // Do work with cfg2 here.
        } // cfg2.Dispose() is called automatically here.
    }
}
