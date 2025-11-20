using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // ---------- 1. Create a filter ----------
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.Id = "colorBurnFilter";
        root.AppendChild(filter);

        // ---------- 2. Add two source graphics ----------
        // (In a real scenario you would reference existing graphics;
        // here we just create two dummy rectangles as inputs.)
        var src1 = doc.CreateElement<SVGRectElement>();
        src1.SetAttribute("x", "0");
        src1.SetAttribute("y", "0");
        src1.SetAttribute("width", "200");
        src1.SetAttribute("height", "200");
        src1.SetAttribute("fill", "red");
        root.AppendChild(src1);

        var src2 = doc.CreateElement<SVGRectElement>();
        src2.SetAttribute("x", "50");
        src2.SetAttribute("y", "50");
        src2.SetAttribute("width", "200");
        src2.SetAttribute("height", "200");
        src2.SetAttribute("fill", "blue");
        root.AppendChild(src2);

        // ---------- 3. Create the <feBlend> element ----------
        var blend = doc.CreateElement<SVGFEBlendElement>();
        // The Mode property expects a ushort; we pass the constant that
        // corresponds to the SVG value “color_burn”.
        blend.Mode = SVGFEBlendElement.SVG_FEBLEND_MODE_COLOR_BURN;
        // Connect the two inputs (the default input names are “SourceGraphic”
        // and “BackgroundImage”, but you can also use in/out attributes).
        blend.In = "SourceGraphic";
        blend.In2 = "BackgroundImage";

        filter.AppendChild(blend);

        // ---------- 4. Apply the filter to one of the shapes ----------
        src2.SetAttribute("filter", "url(#colorBurnFilter)");

        // Save the result
        doc.Save("ColorBurnExample.svg");
        Console.WriteLine("SVG with color‑burn blend saved.");
    }
}
