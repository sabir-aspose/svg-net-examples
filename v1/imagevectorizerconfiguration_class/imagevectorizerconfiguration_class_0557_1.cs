using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using System.Drawing;          // for Color

class Program
{
    static void Main()
    {
        // 1️⃣ Create and customise the configuration
        var cfg = new ImageVectorizerConfiguration
        {
            // Transparent white is the default – change if you need a solid background
            BackgroundColor = Color.White,

            // Reduce the colour palette to 15 colours (default is 25)
            ColorsLimit = 15,

            // Limit the image “area” (width × height) to 1 200 000 pixels
            ImageSizeLimit = 1_200_000
        };

        // 2️⃣ Initialise the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(cfg);

        // 3️⃣ Vectorise a raster file (PNG, JPG, …) – the method name is Vectorize
        //    (the returned object is an SVGDocument)
        SVGDocument svgDoc = vectorizer.Vectorize("input.png");

        // 4️⃣ Save the resulting SVG
        svgDoc.Save("output.svg");

        Console.WriteLine("Vectorisation completed – SVG saved as output.svg");
    }
}
