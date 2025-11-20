using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Mutations;

class Program
{
    static void Main()
    {
        // Create the options collection for a MutationObserver
        var init = new MutationObserverInit
        {
            // Standard strongly‑typed properties
            Attributes = true,
            AttributeOldValue = true,
            AttributeFilter = new List<string> { "fill", "stroke" }
        };

        // Add a custom option directly via the dictionary interface
        init["subtree"] = true;               // key = "subtree", value = true

        // Explicitly obtain the enumerator and iterate
        IEnumerator<KeyValuePair<string, object>> enumerator = init.GetEnumerator();
        while (enumerator.MoveNext())
        {
            var kv = enumerator.Current;
            Console.WriteLine($"{kv.Key} = {kv.Value}");
        }

        // The same can be written more concisely with foreach:
        // foreach (var kv in init) Console.WriteLine($"{kv.Key} = {kv.Value}");
    }
}
