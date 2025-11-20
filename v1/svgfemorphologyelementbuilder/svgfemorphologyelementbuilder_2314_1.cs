using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;   // contains MorphologyOperator enum

class Program
{
    static void Main()
    {
        // 1. Create the builder (default constructor)
        var morphologyBuilder = new SVGFEMorphologyElementBuilder();

        // 2. Choose the operation – here we use “dilate”
        morphologyBuilder.Operator(MorphologyOperator.Dilate);

        // 3. Define the radius (rx = 3, ry = 3 – same value for both axes)
        morphologyBuilder.Radius(3);

        // 4. Build the <feMorphology> element
        SVGFEMorphologyElement feMorphology = morphologyBuilder.Build();

        // The resulting element (feMorphology) can now be inserted into a
        // <filter> element and the filter can be applied to any SVG graphic.
        // (Insertion into a filter and saving the document are standard SVG
        // operations and are not shown here because they are outside the
        // scope of the builder API.)
    }
}
