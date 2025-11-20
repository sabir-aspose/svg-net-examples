using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM types (IGlobalEventHandlers, DOMEventHandler)

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains an editable foreignObject.
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <foreignObject x='10' y='10' width='180' height='80'>
                <body xmlns='http://www.w3.org/1999/xhtml' contenteditable='true'>
                    Edit me…
                </body>
            </foreignObject>
        </svg>";

        // Parse the SVG string.
        var document = new SvgDocument();
        document.LoadSvg(svgXml);

        // 2. The root <svg> element implements IGlobalEventHandlers.
        var root = document.RootElement;               // type: SvgSvgElement (inherits IGlobalEventHandlers)

        // 3. Subscribe to the OnInput event.
        root.OnInput += OnSvgInput;

        // 4. (Optional) Render the document – the handler will be invoked
        //    automatically when the SVG is later processed by Aspose.SVG's
        //    interactive engine (e.g., during a conversion that simulates user input).
        //    Here we just keep the program alive to illustrate the subscription.
        Console.WriteLine("SVG loaded – OnInput handler attached. Press Enter to exit.");
        Console.ReadLine();
    }

    // 5. Event handler matching the DOMEventHandler delegate.
    private static void OnSvgInput(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnInput event fired on element: " + ((ISvgElement)sender).TagName);
    }
}
