using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svgDoc = new SVGDocument();

        // Build a <filter> element and add an <feMorphology> primitive
        svgDoc.RootElement()
              .AddFilter(filter =>                     // <filter>
              {
                  filter.AddFeMorphology(morph =>      // <feMorphology>
                  {
                      // Typical configuration (shown as comments – the
                      // actual properties are part of SVGFEMorphologyElementBuilder)
                      // morph.Operator = MorphologyOperator.Dilate;
                      // morph.Radius   = (2.0, LengthType.UserSpaceOnUse);
                      // morph.In       = "SourceGraphic";
                      // morph.Result   = "morphed";
                  });
              });

        // Save the SVG – the file now contains a filter with <feMorphology>
        svgDoc.Save("MorphologyExample.svg");
    }
}
