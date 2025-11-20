using System;
using Aspose.Svg.IO;          // <-- the IO helpers
using Aspose.Svg;             // <-- core SVG classes (e.g., SvgDocument)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svg = new SvgDocument("sample.svg");

        // 2. Create a stream provider that will open a FileStream for the output file.
        //    The provider implements ICreateStreamProvider, so it can be handed to
        //    rendering APIs that expect that interface.
        ICreateStreamProvider streamProvider = new FileCreateStreamProvider("output.png");

        // 3. (Illustrative) Pass the provider to a rendering device.
        //    The actual rendering call depends on the rendering namespace you use
        //    (e.g., Aspose.Svg.Rendering.Image). Here we only show the creation of
        //    the provider, because the rendering APIs are outside the scope of the
        //    retrieved documentation.
        Console.WriteLine("Stream provider ready – pass it to a rendering device.");
    }
}
