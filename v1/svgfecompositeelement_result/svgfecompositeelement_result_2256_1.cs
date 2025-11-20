using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feComposite> primitive
        //    – combine SourceGraphic and SourceAlpha
        //    – use the "over" operator
        //    – give the output a name "compResult"
        var feComposite = new SVGFECompositeElementBuilder()
            .In1("SourceGraphic")
            .In2("SourceAlpha")
            .Operator(CompositeOperator.Over)   // sets the operator attribute
            .Result("compResult")               // sets the result attribute
            .Build();                           // returns an SVGFECompositeElement

        // 4. Append the primitive to the filter
        filter.AppendChild(feComposite);

        // 5. Read back the result attribute via the Result property
        SVGAnimatedString resultAttr = ((SVGFECompositeElement)feComposite).Result;
        Console.WriteLine($"Result attribute value: {resultAttr.BaseVal}");
        // Output: Result attribute value: compResult
    }
}
