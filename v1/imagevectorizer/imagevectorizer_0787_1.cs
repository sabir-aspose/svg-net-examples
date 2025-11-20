using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1️⃣  Create a configuration (optional – you can use the default one)
        var config = new ImageVectorizerConfiguration
        {
            // Example: set a solid white background instead of the default transparent white
            BackgroundColor = System.Drawing.Color.White
        };

        // 2️⃣  Initialise the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(config);

        // 3️⃣  Vectorize a raster image file – returns an SVGDocument
        SVGDocument svgDoc = vectorizer.Vectorize(@"C:\Images\sample.png");

        // 4️⃣  (Optional) Save the SVG markup to a file.
        //      SVGDocument has a Save method in the Aspose.SVG API, but the exact overload
        //      is not shown in the provided context, so we illustrate the idea only.
        // svgDoc.Save(@"C:\Images\sample.svg");
        Console.WriteLine("Vectorization completed.");
    }
}
