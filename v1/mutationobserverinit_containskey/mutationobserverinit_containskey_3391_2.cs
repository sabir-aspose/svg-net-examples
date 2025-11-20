using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom.Mutations;       // MutationObserverInit lives here

class Program
{
    static void Main()
    {
        // 1. Create an options collection for a MutationObserver
        var init = new MutationObserverInit();

        // 2. Add a few options – the class implements IDictionary<string,object>
        init["attributes"]      = true;          // observe attribute changes
        init["attributeOldValue"] = true;        // keep the old value
        init["subtree"]         = false;         // do not observe the whole subtree

        // 3. Use ContainsKey to test whether a particular option was set
        Console.WriteLine($"Contains 'attributes' ? {init.ContainsKey("attributes")}");
        Console.WriteLine($"Contains 'characterData' ? {init.ContainsKey("characterData")}");

        // 4. (Optional) Retrieve the value safely with TryGetValue
        if (init.TryGetValue("attributes", out object attrValue))
        {
            Console.WriteLine($"'attributes' value = {attrValue}");
        }
    }
}
