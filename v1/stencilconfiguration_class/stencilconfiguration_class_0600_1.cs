using System.Drawing;                 // for Color
using Aspose.Svg;                      // core namespace
using Aspose.Svg.ImageVectorization;   // vectorizer classes

class Program
{
    static void Main()
    {
        // 1. Create a stencil configuration – mono‑colour red lines
        var stencil = new StencilConfiguration
        {
            Type  = StencilType.MonoColor,   // apply stencil effect
            Color = Color.Red                // line colour
        };

        // 2. Plug the stencil config into the vectorizer configuration
        var vecConfig = new ImageVectorizerConfiguration
        {
            Stencil = stencil                 // ← here the effect is enabled
        };

        // 3. Run the vectorizer (example: convert a PNG to SVG)
        using (var raster = Image.Load(@"C:\Images\photo.png"))
        using (var vectorizer = new ImageVectorizer(raster, vecConfig))
        {
            var svgDoc = vectorizer.Vectorize();   // returns an SvgDocument
            svgDoc.Save(@"C:\Images\photo_stencil.svg");
        }
    }
}
