using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new Document();

        // 2. Build a <foreignObject> that contains a simple HTML <input>.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    so we can call OnInput on it.
        var foreignObject = new SvgForeignObjectBuilder()
            .SetX(20)                     // position
            .SetY(20)
            .SetWidth(200)
            .SetHeight(30)
            // 3. Attach a JavaScript handler that will be called on every input event.
            .OnInput("function(evt){ console.log('User typed: ' + evt.target.value); }")
            // 4. Add the inner HTML (an <input> element) that actually raises the event.
            .SetInnerHtml("<input type='text' placeholder='type here'/>")
            .Build();                     // produce the concrete SvgForeignObject node

        // 5. Append the built element to the root <svg>.
        doc.RootElement.AppendChild(foreignObject);

        // 6. Save the SVG file.
        doc.Save("OnInputExample.svg");
    }
}
