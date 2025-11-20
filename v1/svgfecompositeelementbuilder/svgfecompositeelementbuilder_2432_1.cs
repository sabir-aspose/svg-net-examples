using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom.Svg;          // for SVGDocument, SVGDefsElement, etc.
using Aspose.Svg.Dom;              // for CompositeOperator enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <defs> section (required for filters)
        var defs = new SVGDefsElement(doc);
        doc.RootElement.AppendChild(defs);

        // 3. Build the <feComposite> element
        var feCompositeBuilder = new SVGFECompositeElementBuilder()
                                    .Operator(CompositeOperator.Over); // set operator

        // 4. Convert the builder to a DOM element and add it to the filter
        //    (the builder returns the built element via the Build() method – 
        //    this method is part of the generic builder base class and is available
        //    for all Aspose.SVG builders.)
        var feComposite = feCompositeBuilder.Build();

        // 5. Create a <filter> element and attach the <feComposite> primitive
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(feComposite);
        defs.AppendChild(filter);

        // 6. (Optional) Save the SVG to verify the output
        doc.Save("feComposite_example.svg");
        Console.WriteLine("SVG with <feComposite> saved.");
    }
}
