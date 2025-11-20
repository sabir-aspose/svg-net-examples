using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        SVGFilterElement filter = doc.RootElement.AppendChild<SVGFilterElement>();

        // 3. Build an <feDisplacementMap> primitive.
        //    Here we set the second input (in2) to the built‑in SourceAlpha.
        filter.AppendChild<SVGFEDisplacementMapElementBuilder>()
              .In2(FilterInput.SourceAlpha)   // ← sets the ‘in2’ attribute
              .Result("dispMap")              // give the primitive a result name
              .Build();                       // creates the actual <feDisplacementMap> node

        // 4. (Optional) Apply the filter to a rectangle so you can see the effect.
        var rect = doc.RootElement.AppendChild<SVGRectElement>();
        rect.Width = 200;
        rect.Height = 200;
        rect.Fill = new SVGPaint("lightblue");
        rect.SetAttribute("filter", $"url(#{filter.Id})");

        // 5. Save the SVG.
        doc.Save("DisplacementMapExample.svg");
    }
}
