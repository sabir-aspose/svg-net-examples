using System;
using System.Collections.Generic;
using Aspose.Svg;                     // Aspose.Svg namespace
using Aspose.Svg.Dom.Mutations;      // MutationObserver* classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create a MutationObserverInit and fill it with a few options.
        var init = new MutationObserverInit();
        // The collection works like a dictionary – you can add entries by key.
        init["attributes"] = true;
        init["childList"]  = true;
        init["subtree"]    = false;

        // 2️⃣ Prepare a destination array that can hold the pairs.
        var destination = new KeyValuePair<string, object>[init.Count];

        // 3️⃣ Copy the entries into the array, starting at index 0.
        init.CopyTo(destination, 0);

        // 4️⃣ Show the copied data.
        Console.WriteLine("Options copied to array:");
        foreach (var kvp in destination)
        {
            Console.WriteLine($"  {kvp.Key} = {kvp.Value}");
        }

        // (Optional) Use the init object with a real observer.
        // var observer = new MutationObserver((records, obs) => { /* … */ });
        // observer.Observe(someNode, init);
    }
}
