using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom.Mutations;      // MutationObserver related types

class Program
{
    static void Main()
    {
        // 1. Create an options collection for a MutationObserver
        var init = new MutationObserverInit
        {
            // Pre‑populate a few known options
            Attributes = true,
            AttributeOldValue = true
        };

        // 2. Add a custom option manually (the dictionary nature allows any key)
        init["customOption"] = "myValue";

        // 3. Try to read a known key
        if (init.TryGetValue("Attributes", out object attrVal))
            Console.WriteLine($"Attributes option = {attrVal}");

        // 4. Try to read the custom key
        if (init.TryGetValue("customOption", out object customVal))
            Console.WriteLine($"customOption = {customVal}");

        // 5. Attempt to read a non‑existent key – should return false
        if (!init.TryGetValue("NonExistingKey", out _))
            Console.WriteLine("NonExistingKey not found.");
    }
}
