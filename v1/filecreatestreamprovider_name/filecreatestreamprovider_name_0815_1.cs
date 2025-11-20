using System;
using System.IO;
using Aspose.Svg;          // general Aspose.SVG namespace
using Aspose.Svg.IO;      // FileCreateStreamProvider lives here

class Program
{
    static void Main()
    {
        // Create a provider that will write files into the current folder
        using (var provider = new FileCreateStreamProvider())
        {
            // Set the base file name – this is the value of the Name property
            provider.Name = "MyRenderedPage";

            // Ask the provider for a stream to write a PNG image
            // The extension is supplied here; the final file will be
            // "MyRenderedPage.png" in the current directory.
            using (Stream outStream = provider.GetStream(provider.Name, "png"))
            using (var writer = new StreamWriter(outStream))
            {
                // In a real scenario you would render SVG data into the stream.
                // For the demo we just write a text placeholder.
                writer.WriteLine("This stream would contain a rendered PNG image.");
            }

            // The provider automatically disposes the underlying FileStream.
        }

        Console.WriteLine("File created: MyRenderedPage.png");
    }
}
