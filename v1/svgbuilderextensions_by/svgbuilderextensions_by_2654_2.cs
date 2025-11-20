using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load or create an SVG document
        var doc = new SvgDocument();

        // Example: building a filter primitive (the exact builder type depends on the method)
        var filter = doc.RootElement
                        .AddFilter()
                        .AddGaussianBlur()
                        // .By("someValue")   // <-- replace with the actual method once identified
                        .Result("blurResult");   // using a known method for illustration

        // Save the SVG
        doc.Save("output.svg");
    }
}
