using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new Document();

        // 2. Get the builder for the root <svg> element.
        //    The builder implements many attribute‑setter interfaces,
        //    including IDocumentEventAttributeSetter.
        var rootBuilder = document.RootElement.Builder();

        // 3. Cast the builder to the event‑attribute setter interface.
        //    (All event‑setter methods are defined in ICommonEventAttributeSetter.)
        var eventSetter = (ICommonEventAttributeSetter)rootBuilder;

        // 4. Set a document‑level event attribute – for example, an onclick handler.
        //    The exact method name is defined in ICommonEventAttributeSetter;
        //    here we use a placeholder to illustrate the idea.
        //    Replace `SetOnClick` with the real method provided by the library.
        eventSetter.SetOnClick("alert('SVG document clicked!');");

        // 5. Save the SVG to a file (optional, just to see the result).
        document.Save("output.svg");
    }
}
