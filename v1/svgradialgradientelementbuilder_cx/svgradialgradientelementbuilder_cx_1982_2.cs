using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a radial gradient to the <defs> section
        //    – give it an id so we can reference it later
        //    – set the centre (cx, cy) and radius (r) using the builder
        doc.RootElement.AddRadialGradient(
            id: "myGrad",
            extend: radial =>
            {
                radial
                    .Cx(30, LengthType.Percent)   // centre X = 30%
                    .Cy(30, LengthType.Percent)   // centre Y = 30%
                    .R (50, LengthType.Percent);  // radius = 50%
                // (other gradient attributes such as stops can be added here)
            });

        // 3. Save the SVG – you will see a <radialGradient id="myGrad" cx="30%" …/> element
        doc.Save("radialGradient.svg");
    }
}
