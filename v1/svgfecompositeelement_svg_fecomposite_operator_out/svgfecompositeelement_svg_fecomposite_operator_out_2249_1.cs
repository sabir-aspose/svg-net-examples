using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Build a filter that uses <feComposite> with operator="out"
        var filter = new SvgFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SvgFECompositeElementBuilder()
                    .In1("SourceGraphic")          // first input
                    .In2("SourceAlpha")           // second input
                    .Operator(CompositeOperator.Out) // <-- uses SVG_FECOMPOSITE_OPERATOR_OUT
                    .Result("compOut"))
            .Build();

        // 3. Attach the filter to the document
        doc.RootElement.AppendChild(filter);

        // 4. Create a rectangle that will be filtered
        var rect = new SvgRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("red")
            .Filter("url(#myFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG (or render it)
        doc.Save("CompositeOutExample.svg");
        Console.WriteLine("SVG created with feComposite operator='out'.");
    }
}
