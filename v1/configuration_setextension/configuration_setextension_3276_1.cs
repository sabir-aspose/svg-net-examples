using System;
using Aspose.Svg;                     // Aspose.SVG namespace
using Aspose.Svg.Services;           // for IConfigurationExtension (if needed)

// 1. Create a very simple configuration extension.
//    The real interface members are not shown in the docs, so we implement it as an empty class.
public class MyExtension : IConfigurationExtension
{
    // Add any custom logic here (e.g., register services, change defaults, etc.)
}

// 2. Register the extension with Aspose.SVG.
public class Program
{
    public static void Main()
    {
        // Create the extension instance
        var extension = new MyExtension();

        // Register it – after this call the extension will be applied to all
        // Configuration objects created by the library.
        Configuration.SetExtension(extension);

        // Example usage of a Configuration object (optional, just to show it works)
        using (var cfg = Configuration.Create())
        {
            // cfg can now be used for loading, rendering, saving, etc.
            Console.WriteLine("Configuration created with custom extension.");
        }
    }
}
