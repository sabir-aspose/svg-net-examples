using System;
using System.Collections.Generic;
using Aspose.Svg.Dom.Mutations;   // contains MutationObserverInit

class Program
{
    static void Main()
    {
        // 1. Create the options collection for a MutationObserver
        var init = new MutationObserverInit();

        // 2. Add a couple of options – the dictionary works with string keys
        //    and object values (bool, string, List<string>, etc.).
        init["attributes"] = true;               // observe attribute changes
        init["childList"]  = false;              // do NOT observe child list changes

        // 3. Build a KeyValuePair that we want to test for existence
        var kvp = new KeyValuePair<string, object>("attributes", true);

        // 4. Use Contains to see if that exact pair is already stored
        bool hasPair = init.Contains(kvp);

        Console.WriteLine($"Contains the pair (attributes, true) ? {hasPair}");

        // 5. Demonstrate a negative check
        var missingKvp = new KeyValuePair<string, object>("childList", true);
        Console.WriteLine($"Contains the pair (childList, true) ? {init.Contains(missingKvp)}");
    }
}
