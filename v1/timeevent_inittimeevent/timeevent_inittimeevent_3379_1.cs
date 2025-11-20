using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;
using Aspose.Svg.Dom.Views;   // contains IAbstractView

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SvgDocument();               // empty document for the demo

        // 2. Obtain a view – the default view of the document can be used.
        //    If you do not need a view, you may pass null.
        IAbstractView view = doc.DefaultView;

        // 3. Create a TimeEvent instance.
        var timeEvent = new TimeEvent();

        // 4. Initialise the event.
        //    Here we create a "beginEvent" with no extra detail.
        timeEvent.InitTimeEvent(
            typeArg: "beginEvent",   // event type
            viewArg: view,           // associated view (or null)
            detailArg: 0L);          // optional numeric detail

        // 5. (Optional) Dispatch the event – this step is outside the
        //    scope of the InitTimeEvent documentation, but shows typical usage.
        //    doc.DispatchEvent(timeEvent);   // uncomment if you have a target.

        Console.WriteLine($"TimeEvent initialized: Type = {timeEvent.Type}");
    }
}
