using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        var filterBuilder = doc.RootElement()
                               .AddFilter(f => f
                                   .Id("blurFilter")               // give the filter an id
                                   // 3. Inside the filter, add a <feGaussianBlur> primitive.
                                   .AddGaussianBlur(g => g
                                       .In("SourceGraphic")        // <-- set the 'in' attribute
                                       .StdDeviation(5)            // blur radius
                                       .Result("blurred")          // name the output of this primitive
                                   ));

        // 4. Apply the filter to a rectangle so we can see the effect.
        doc.RootElement()
           .AddRect(r => r
               .X(10).Y(10).Width(200).Height(100)
               .Fill("steelblue")
               .Filter("url(#blurFilter)"));   // reference the filter defined above

        // 5. Save the SVG.
        doc.Save("blurred_rect.svg");
        Console.WriteLine("SVG saved as blurred_rect.svg");
    }
}
