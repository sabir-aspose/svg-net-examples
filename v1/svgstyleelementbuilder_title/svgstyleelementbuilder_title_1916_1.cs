using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SVGDocument();

        // Add a <style> element to the root <svg>
        svgDoc.Root.AddStyle(style =>
        {
            // Set the advisory title and the MIME type
            style.Title("Main stylesheet")
                 .Type("text/css");

            // Add a simple CSS rule: all <rect> elements are filled red
            style.AddRule("rect", rule =>
            {
                rule.AddProperty("fill", "red");
            });
        });

        // Add a rectangle so the style can be seen
        svgDoc.Root.AddRect(rect =>
        {
            rect.X = 10;
            rect.Y = 10;
            rect.Width = 100;
            rect.Height = 50;
        });

        // Save the SVG file
        svgDoc.Save("output.svg");
    }
}
