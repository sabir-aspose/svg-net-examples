using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a <filter> element that contains a Gaussian‑blur primitive.
        //    The primitive’s “result” attribute is set to "blurResult".
        var filter = doc.RootElement()
                       .Filter(f => f
                           .GaussianBlur(g => g
                               .In("SourceGraphic")   // input source
                               .Result("blurResult"))); // <-- sets the result attribute

        // 3. Apply the filter to a rectangle so the blur can be seen.
        doc.RootElement()
           .Rect(r => r
               .X(20).Y(20).Width(200).Height(100)
               .Fill("steelblue")
               .Filter(filter.Id));   // reference the filter by its id

        // 4. Save the SVG file.
        doc.Save("ResultExample.svg");
    }
}
