using System;
using Aspose.Svg.Dom.Mutations;   // contains MutationObserver, MutationObserverInit, MutationRecord

class Program
{
    static void Main()
    {
        // 1️⃣  Create the options for the observer.
        var options = new MutationObserverInit
        {
            // Observe attribute changes …
            Attributes = true,
            // … and keep the old attribute value.
            AttributeOldValue = true
        };

        // 2️⃣  Define the callback that will be invoked for each mutation.
        MutationCallback callback = (records, observer) =>
        {
            foreach (MutationRecord record in records)
            {
                // record.AttributeName  -> name of the changed attribute
                // record.OldValue       -> value *before* the change (available because AttributeOldValue = true)
                Console.WriteLine(
                    $"Attribute '{record.AttributeName}' changed, old value = '{record.OldValue}'.");
            }
        };

        // 3️⃣  Create the observer with the callback.
        var observer = new MutationObserver(callback);

        // -----------------------------------------------------------------
        // At this point you would call observer.Observe(targetNode, options)
        // to start watching a specific SVG element. The call to Observe is
        // part of the Aspose.SVG API (not shown in the extracted docs).
        // -----------------------------------------------------------------

        // 4️⃣  When you are finished, disconnect the observer.
        observer.Disconnect();
    }
}
