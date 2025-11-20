using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document object.
        //    (SvgDocument.Load is the typical entry point – the exact overload
        //     may vary, but it returns a Document that implements IWindow.)
        Document svgDoc = SvgDocument.Load("sample.svg");

        // 2. Obtain the window that hosts the loaded document.
        //    The Document itself implements IWindow, so we can cast it.
        IWindow window = (IWindow)svgDoc;

        // 3. Get the newest DOM Document from the window.
        Document dom = window.Document;

        // 4. Work with the DOM – for example, print the name of the root element.
        //    The root element is accessible through DocumentElement (standard DOM API).
        Console.WriteLine($"Root element: {dom.DocumentElement.NodeName}");
    }
}
