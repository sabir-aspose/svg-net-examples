using System;
using System.Drawing;                 // for Color
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a configuration and tweak a few options
        var cfg = new ImageVectorizerConfiguration
        {
            // Transparent white is the default, but we set it explicitly
            BackgroundColor = Color.FromArgb(0, 255, 255, 255),

            // Reduce the colour palette to speed up processing
            ColorsLimit = 16,

            // Limit the total pixel count (width × height)
            ImageSizeLimit = 1_200_000
        };

        // 2️⃣ Initialise the vectorizer and assign the configuration
        var vectorizer = new ImageVectorizer
        {
            Configuration = cfg          // <-- the property we are discussing
        };

        // 3️⃣ Vectorize a raster image (PNG, JPG, …) and obtain an SVG document
        SVGDocument svgDoc = vectorizer.Vectorize(@"C:\Images\sample.png");

        // 4️⃣ Save the resulting SVG
        svgDoc.Save(@"C:\Images\sample_vectorized.svg");
    }
}
