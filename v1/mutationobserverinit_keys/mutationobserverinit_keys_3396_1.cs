using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Create a MutationObserverInit and set a few options
        var init = new MutationObserverInit
        {
            ["childList"] = true,
            ["attributes"] = true,
            ["subtree"]   = false
        };

        // Retrieve the collection of keys that have been added
        ICollection<string> optionNames = init.Keys;

        Console.WriteLine("Options supplied to MutationObserverInit:");
        foreach (string name in optionNames)
        {
            // Use the indexer to read the value for each key
            Console.WriteLine($"  {name} = {init[name]}");
        }
    }
}
