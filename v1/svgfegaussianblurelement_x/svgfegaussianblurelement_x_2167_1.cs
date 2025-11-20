using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Add a <filter> element that will contain the blur primitive
        var filter = (SvgFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myBlur");
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feGaussianBlur> element
        var blur = (SVGFEGaussianBlurElement)doc.CreateElement("feGaussianBlur");
        // set the blur radius (stdDeviation)
        blur.SetStdDeviation(4.0f, 4.0f);
        filter.AppendChild(blur);

        // 4. Read the X attribute via the X property
        SVGAnimatedLength xAttr = blur.X;               // <-- the property you asked about
        // The SVGAnimatedLength object contains the base value (static) and the animated value.
        // Here we just output the base value (if it exists).
        Console.WriteLine($"<feGaussianBlur> X attribute base value = {xAttr.BaseVal.Value}");

        // (Optional) Save the SVG to see the generated markup
        doc.Save("blur.svg");
    }
}
