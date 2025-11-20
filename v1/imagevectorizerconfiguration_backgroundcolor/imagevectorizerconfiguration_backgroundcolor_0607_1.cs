using System;
using System.Drawing;                     // for Color
using Aspose.Svg;                         // core types
using Aspose.Svg.ImageVectorization;      // ImageVectorizer & config

class Program
{
    static void Main()
    {
        // 1. Create a configuration and set a solid background colour.
        var cfg = new ImageVectorizerConfiguration
        {
            BackgroundColor = Color.White   // any System.Drawing.Color you need
        };

        // 2. Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // 3. Vectorize a raster file (PNG, JPG, …) – replace with your file path.
        using (var svgDoc = vectorizer.Vectorize(@"C:\Images\photo.png"))
        {
            // 4. Save the generated SVG.
            svgDoc.Save(@"C:\Images\photo_vectorized.svg");
        }
    }
}
