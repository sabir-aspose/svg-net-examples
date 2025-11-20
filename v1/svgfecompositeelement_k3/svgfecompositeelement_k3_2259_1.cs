using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that uses the arithmetic operator
        var filter = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddChild(
                new SVGFECompositeElementBuilder()
                    .Operator(SVGFECompositeOperator.Arithmetic) // arithmetic mode
                    .K1(0)   // optional – default 0
                    .K2(0)   // optional – default 0
                    .K3(0.5) // <-- set the k3 attribute to 0.5
                    .K4(0)   // optional – default 0
                    .In("SourceGraphic")
                    .In2("BackgroundImage")
                    .Result("composite")
            )
            .Build();

        // 3. Append the filter to the document’s <defs>
        doc.RootElement.AppendChild(filter);

        // 4. Retrieve the built <feComposite> element and read K3
        var feComposite = filter.GetElementsByTagName("feComposite")[0] as SVGFECompositeElement;
        double k3Value = feComposite.K3.BaseVal;   // SVGAnimatedNumber -> BaseVal holds the numeric value
        System.Console.WriteLine($"k3 = {k3Value}");

        // (optional) Save the SVG to verify the attribute is present
        doc.Save("output.svg");
    }
}
