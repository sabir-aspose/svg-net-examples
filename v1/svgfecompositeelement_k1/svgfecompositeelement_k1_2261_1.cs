using Aspose.Svg;                     // SVGDocument, SVGDocument.Save
using Aspose.Svg.Builder;             // SVGFECompositeElementBuilder
using Aspose.Svg.Filters;             // SVGFECompositeElement

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Build a new <feComposite> and set k1 = 0.4
        // -------------------------------------------------
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                   .K1(0.4);               // sets the ‘k1’ attribute

        // The builder returns the built element when Build() is called.
        // (Build() is the standard method of all Aspose.SVG builders.)
        SVGFECompositeElement composite = compositeBuilder.Build();

        // Create a fresh SVG document and add the filter primitive.
        var doc = new SVGDocument();
        doc.RootElement.AppendChild(composite);
        doc.Save("created.svg");

        // -------------------------------------------------
        // 2. Load an existing SVG and read its k1 value
        // -------------------------------------------------
        var loadedDoc = new SVGDocument("created.svg");

        // Find the first <feComposite> element (simplified lookup)
        var feComposite = (SVGFECompositeElement)loadedDoc.RootElement
                               .GetElementsByTagName("feComposite")[0];

        // Access the K1 property – it returns an SVGAnimatedNumber.
        SVGAnimatedNumber k1Animated = feComposite.K1;

        // The animated number can be inspected (e.g., its BaseVal) if needed.
        // Here we simply write the object’s type to the console.
        System.Console.WriteLine($"K1 type: {k1Animated.GetType().Name}");
    }
}
