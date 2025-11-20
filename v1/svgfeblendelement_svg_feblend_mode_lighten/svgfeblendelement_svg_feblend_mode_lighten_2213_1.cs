using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class LightenBlendDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter element that will contain the blend primitive
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.Id = "lightenBlend";
        doc.RootElement.AppendChild(filter);

        // 3. Create the feBlend primitive
        var blend = doc.CreateElement<SVGFEBlendElement>();
        //   – first input: the source graphic
        blend.In = new SVGAnimatedString("SourceGraphic");
        //   – second input: a solid red rectangle (for demo)
        blend.In2 = new SVGAnimatedString("SourceAlpha");
        //   – set the blend mode to “lighten”
        blend.Mode = new SVGAnimatedEnumeration(
            SVGFEBlendElement.SVG_FEBLEND_MODE_LIGHTEN);
        //   – optional result name
        blend.Result = new SVGAnimatedString("blended");

        // 4. Add the primitive to the filter
        filter.AppendChild(blend);

        // 5. Apply the filter to a simple rectangle
        var rect = doc.CreateElement<SVGRectElement>();
        rect.X = new SVGAnimatedLength("10");
        rect.Y = new SVGAnimatedLength("10");
        rect.Width = new SVGAnimatedLength("180");
        rect.Height = new SVGAnimatedLength("180");
        rect.Fill = new SVGAnimatedPaint("red");
        rect.SetAttribute("filter", "url(#lightenBlend)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("lighten_blend.svg");
    }
}
