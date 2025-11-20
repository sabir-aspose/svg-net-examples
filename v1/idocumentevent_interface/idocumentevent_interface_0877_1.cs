using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // Document, Node, etc.
using Aspose.Svg.Dom.Events;          // IDocumentEvent, Event

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. The document also implements IDocumentEvent
        IDocumentEvent docEvent = (IDocumentEvent)doc;

        // 3. Create a generic UI event (any supported type can be used)
        Event uiEvent = docEvent.CreateEvent("UIEvent");

        // 4. The event is now ready to be initialized and dispatched.
        //    For this minimal demo we just show its type.
        Console.WriteLine($"Created event of type: {uiEvent.GetType().Name}");
    }
}
