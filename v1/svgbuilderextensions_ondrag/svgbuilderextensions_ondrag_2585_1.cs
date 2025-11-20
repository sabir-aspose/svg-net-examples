using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element and attach an ondrag handler
        svgDoc.RootElement()
              .AddRect()                                   // create <rect>
              .SetAttribute("x", "20")                     // position & size
              .SetAttribute("y", "20")
              .SetAttribute("width", "150")
              .SetAttribute("height", "80")
              .SetAttribute("fill", "lightblue")
              .OnDrag("handleRectDrag(evt)");              // <-- OnDrag usage

        // 3. Add a simple script that will be called while dragging
        svgDoc.RootElement()
              .AddScript()
              .SetAttribute("type", "text/ecmascript")
              .SetContent(@"
                function handleRectDrag(evt) {
                    console.log('Rect is being dragged');
                }
              ");

        // 4. Save the SVG file
        svgDoc.Save("drag_example.svg");
    }
}
