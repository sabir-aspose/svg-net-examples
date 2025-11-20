using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1. Optional – configure the vectorizer (e.g., set a background colour)
        var cfg = new ImageVectorizerConfiguration
        {
            // BackgroundColor = System.Drawing.Color.White;   // uncomment if you need a solid background
        };

        // 2. Create the vectorizer (you can also use the parameter‑less ctor)
        var vectorizer = new ImageVectorizer(cfg);

        // 3. Vectorize a raster file – you can pass a file path or a stream
        string rasterPath = @"C:\Images\sample.png";
        SVGDocument svgDoc = vectorizer.Vectorize(rasterPath);

        // 4. The resulting SVGDocument can now be saved, rendered, or further edited.
        //    Example (if you have a Save method on SVGDocument):
        //    svgDoc.Save(@"C:\Images\sample.svg");
        Console.WriteLine("Vectorization completed.");
    }
}
