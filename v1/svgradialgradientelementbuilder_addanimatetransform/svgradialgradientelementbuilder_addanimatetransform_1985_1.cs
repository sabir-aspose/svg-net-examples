using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <radialGradient> element
        var radialGrad = new SVGRadialGradientElementBuilder()
            // Add an animateTransform that rotates the gradient over 5 seconds
            .AddAnimateTransform(atb =>
            {
                // The following calls are typical for SVGAnimateTransformElementBuilder.
                // They are shown as examples – replace with the actual API you have.
                atb.SetAttribute("attributeName", "gradientTransform");
                atb.SetAttribute("type", "rotate");
                atb.SetAttribute("from", "0");
                atb.SetAttribute("to", "360");
                atb.SetAttribute("dur", "5s");
                atb.SetAttribute("repeatCount", "indefinite");
            })
            // You could chain other gradient‑specific settings here (e.g., stops)
            .Build();   // Build returns the concrete SVGRadialGradientElement

        // Append the gradient to the <defs> section of the document
        var defs = doc.RootElement.GetOrCreateChild<SVGDefsElement>();
        defs.AppendChild(radialGrad);

        // Use the gradient in a simple circle
        var circle = new SVGCircleElement(doc);
        circle.SetAttribute("cx", "150");
        circle.SetAttribute("cy", "150");
        circle.SetAttribute("r",  "100");
        circle.SetAttribute("fill", "url(#" + radialGrad.Id + ")");
        doc.RootElement.AppendChild(circle);

        // Save the SVG
        doc.Save("RadialGradientWithAnimation.svg");
    }
}
