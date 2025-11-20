using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Create a vectorizer – you can pass a custom configuration if needed
        var vectorizer = new ImageVectorizer();          // default configuration

        // 2. Vectorize an image from a file path
        string rasterPath = @"C:\Images\sample.png";
        SVGDocument svgDoc = vectorizer.Vectorize(rasterPath);

        // 3. (Optional) Vectorize from a stream instead of a file
        // using (FileStream fs = File.OpenRead(rasterPath))
        // {
        //     svgDoc = vectorizer.Vectorize(fs);
        // }

        // 4. The result is an SVGDocument. You can now work with it,
        //    e.g. save it, embed it, or inspect its XML.
        //    (Saving is performed with SVGDocument.Save – see the SDK docs for details.)
        Console.WriteLine("Vectorization completed. SVGDocument object created.");
    }
}
