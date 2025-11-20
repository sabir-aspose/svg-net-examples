using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Builder;       // Builder extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Start building the document.
        svgDoc.Builder()
            // 3. Add the <svg> root element.
            .AddSvg(svg =>
            {
                // 4. Set the 'class' attribute on the <svg> element.
                //    Multiple class names are passed as separate arguments.
                svg.Class("chart", "dark-theme");
            });

        // 5. Save the resulting SVG file.
        svgDoc.Save("chart.svg");
    }
}
