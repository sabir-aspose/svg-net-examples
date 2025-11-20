using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        SvgDocument doc = new SvgDocument();

        // 2. The root <svg> element implements IGlobalEventHandlers
        SvgSvgElement root = doc.RootElement;

        // 3. Subscribe to the focus event
        root.OnFocus += Root_OnFocus;

        // 4. (Optional) Force the element to receive focus – this is just
        //    illustrative; actual focus can be triggered by a viewer or script.
        //    The API for programmatically focusing an element is not shown
        //    in the provided documentation, so we only demonstrate the
        //    subscription here.

        Console.WriteLine("Handler attached. Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Root_OnFocus(object sender, DOMEvent e)
    {
        Console.WriteLine("SVG root element received focus.");
    }
}
