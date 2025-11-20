using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new, empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <rect> element and attach an oncut handler.
        //    The builder returned by AddRect implements the required interfaces,
        //    so OnCut can be called directly.
        svgDoc.RootElement()
              .AddRect(x: 20, y: 20, width: 150, height: 80)   // create a rectangle
              .OnCut("function(e){ console.log('Rectangle cut!'); }"); // oncut script

        // 3. Save the resulting SVG file.
        svgDoc.Save("RectangleWithOnCut.svg");
    }
}
