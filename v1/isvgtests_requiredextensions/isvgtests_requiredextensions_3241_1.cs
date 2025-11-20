using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <mask> element and declare a required extension.
        //    The builder extension sets the requiredExtensions attribute.
        var maskBuilder = doc.RootElement()
                             .AddMask()
                             .RequiredExtensions("http://example.com/myExtension");

        // 3. Build the element – the returned object implements ISVGTests.
        var mask = (ISVGTests)maskBuilder.Build();

        // 4. Read back the declared extensions.
        SVGStringList extensions = mask.RequiredExtensions;

        // 5. Print them (there is only one in this example).
        foreach (string ext in extensions)
            System.Console.WriteLine($"Required extension: {ext}");
    }
}
