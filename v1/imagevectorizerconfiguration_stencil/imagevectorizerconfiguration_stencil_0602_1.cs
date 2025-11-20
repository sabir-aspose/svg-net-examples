using System.Drawing;               // for Color
using Aspose.Svg;                    // core namespace
using Aspose.Svg.ImageVectorization; // vectorizer classes

class Program
{
    static void Main()
    {
        // 1. Create a stencil configuration – mono‑colour black lines.
        var stencil = new StencilConfiguration
        {
            Type  = StencilType.MonoColor,
            Color = Color.Black
        };

        // 2. Attach the stencil config to the vectorizer configuration.
        var cfg = new ImageVectorizerConfiguration
        {
            Stencil = stencil          // <-- the property we are demonstrating
        };

        // 3. Initialise the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(cfg);

        // (Optional) Use the vectorizer to convert an image here.
        // e.g. vectorizer.Vectorize("input.png", "output.svg");
    }
}
