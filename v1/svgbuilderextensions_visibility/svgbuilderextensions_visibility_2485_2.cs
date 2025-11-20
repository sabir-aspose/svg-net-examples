using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svg = new SVGDocument();

        // 2. Build a rectangle inside the root <svg> element.
        //    The builder returned by AddRect implements the required interfaces,
        //    so we can call Visibility on it.
        svg.Root()
           .AddRect(10, 10, 100, 50)          // x, y, width, height
           .Fill("orange")                    // set a fill colour (optional)
           .Visibility(Visibility.Hidden);   // <-- hide the rectangle

        // 3. Save the SVG file.
        svg.Save("hidden-rectangle.svg");
    }
}
