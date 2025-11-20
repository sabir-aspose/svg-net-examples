using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Build a filter that contains a <feConvolveMatrix> primitive
        var filterBuilder = new SVGFilterElementBuilder(doc)
            .Id("sharpenFilter");                     // give the filter an id

        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix(0, -1, 0,                     // a simple sharpen kernel
                          -1, 5, -1,
                          0, -1, 0)
            .Divisor(1)                                 // normalise the kernel
            .TargetX(1)                                 // centre of the kernel
            .TargetY(1)
            .EdgeMode(EdgeMode.Duplicate);              // ← set edge handling

        // 3️⃣ Add the primitive to the filter and put the filter into <defs>
        filterBuilder.Add(convolveBuilder);
        var defs = new SVGDefsElementBuilder(doc).Build();
        defs.AppendChild(filterBuilder.Build());
        doc.RootElement.AppendChild(defs);

        // 4️⃣ Draw a rectangle and apply the filter
        var rect = new SVGRectElementBuilder(doc)
            .X(20).Y(20).Width(200).Height(120)
            .Fill("orange")
            .Filter("url(#sharpenFilter)")
            .Build();
        doc.RootElement.AppendChild(rect);

        // 5️⃣ Save the result
        doc.Save("output.svg");
    }
}
