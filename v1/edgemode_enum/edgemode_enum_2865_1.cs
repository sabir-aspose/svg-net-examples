using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Start building a filter.
        var filterBuilder = new SvgBuilder()
            .BeginFilter("myFilter")                     // <filter id="myFilter">
            .BeginFeConvolveMatrix()                     //   <feConvolveMatrix
                .SetKernelMatrix(new float[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 }) // sample 3×3 kernel
                .SetEdgeMode(EdgeMode.Duplicate)        //   edgeMode="duplicate"
                .EndFeConvolveMatrix()                  //   />
            .EndFilter();                                // </filter>

        // 3. Append the filter definition to the SVG.
        doc.RootNode.AppendChild(filterBuilder.Build());

        // 4. Apply the filter to a simple rectangle.
        var rect = new SvgBuilder()
            .BeginRect()
                .SetX(10).SetY(10).SetWidth(80).SetHeight(80)
                .SetFill("lightblue")
                .SetFilter("url(#myFilter)")
            .EndRect()
            .Build();

        doc.RootNode.AppendChild(rect);

        // 5. Save the result.
        doc.Save("EdgeModeExample.svg");
        Console.WriteLine("SVG with EdgeMode.Duplicate saved.");
    }
}
