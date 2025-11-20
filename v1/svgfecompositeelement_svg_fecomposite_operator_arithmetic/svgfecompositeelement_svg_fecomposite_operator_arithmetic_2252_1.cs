using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Define a filter that uses <feComposite> with the arithmetic operator
        var filter = new SvgFilterElementBuilder()
            .Id("arithFilter")
            // 2‑1. Create the <feComposite> primitive
            .AddFeComposite(composite => composite
                // set the operator to "arithmetic"
                .Operator(CompositeOperator.Arithmetic)   // uses the constant internally
                // optional: set the k‑values (default = 0)
                .K1(0.5f).K2(0.0f).K3(0.0f).K4(0.0f)
                // use the two inputs of the filter
                .In1("SourceGraphic")
                .In2("BackgroundImage"))
            .Build();

        // 3. Attach the filter to a rectangle so we can see the effect
        var rect = new SvgRectElementBuilder()
            .X(10).Y(10).Width(200).Height(150)
            .Fill("red")
            .Filter("url(#arithFilter)")
            .Build();

        // 4. Add elements to the document
        doc.Root.AppendChild(filter);
        doc.Root.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("ArithmeticComposite.svg");
    }
}
