using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces & extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element and attach a mouse‑enter handler.
        //    The handler changes the rectangle’s fill colour when the pointer enters it.
        svgDoc.Root()
              .AddRect()                                   // create <rect>
              .Width(150)                                  // set width
              .Height(100)                                 // set height
              .Fill("lightgray")                           // initial colour
              .OnMouseEnter("evt.target.setAttribute('fill','gold');"); // ← our API call

        // 3. Save the SVG file.
        svgDoc.Save("RectangleWithMouseEnter.svg");
    }
}
