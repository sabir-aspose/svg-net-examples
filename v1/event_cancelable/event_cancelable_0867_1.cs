using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a generic UIEvent (any concrete event works the same)
        UIEvent uiEvent = new UIEvent();

        // 2️⃣ Initialise the event – the third argument is “cancelable”
        //    (type, bubbles, cancelable)
        uiEvent.InitEvent("custom", /*bubbles*/ true, /*cancelable*/ true);

        // 3️⃣ Attach a listener that will try to cancel the event
        uiEvent.AddEventListener("custom", (e) =>
        {
            Console.WriteLine($"Cancelable? {e.Cancelable}");

            if (e.Cancelable)
            {
                // This will prevent the default action for this event
                e.PreventDefault();
                Console.WriteLine("Default action cancelled.");
            }
        }, useCapture: false);

        // 4️⃣ Dispatch the event – the listener runs above
        uiEvent.DispatchEvent(uiEvent);
    }
}
