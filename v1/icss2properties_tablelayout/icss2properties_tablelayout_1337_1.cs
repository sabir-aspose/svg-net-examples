using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // The root <svg> element implements ICSS2Properties
        var root = doc.RootElement as ICSS2Properties;

        // Set the CSS2 table‑layout property – e.g. use the fixed algorithm
        if (root != null)
        {
            root.TableLayout = "fixed";   // same as CSS: table-layout: fixed;
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
