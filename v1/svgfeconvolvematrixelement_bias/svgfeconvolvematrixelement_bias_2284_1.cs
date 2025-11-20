using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feConvolveMatrix primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddFeConvolveMatrix(
                new SVGFEConvolveMatrixElementBuilder()
                    .KernelMatrix(new double[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 }) // sharpen kernel
                    .Divisor(1)               // optional, default = 1
                    .Bias(0.2)                // ← add a bias of 0.2
                    .TargetX(1)               // centre of the 3×3 kernel
                    .TargetY(1));

        // 3. Append the filter to the document’s <defs>
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Apply the filter to a rectangle (just to demonstrate usage)
        var rect = new SVGRectElement()
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("red"),
            Filter = new SVGAnimatedString("url(#myFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 5. Access the bias value after the document is built
        var fe = (SVGFEConvolveMatrixElement)doc.GetElementById("myFilter")
                                                .FirstChild; // the feConvolveMatrix node
        double biasValue = fe.Bias.BaseVal;   // SVGAnimatedNumber → double
        Console.WriteLine($"Bias set on the filter: {biasValue}");

        // 6. Save the SVG (optional)
        doc.Save("output.svg");
    }
}
