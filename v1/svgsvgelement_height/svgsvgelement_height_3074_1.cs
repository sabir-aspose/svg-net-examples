using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for the fluent builder
using Aspose.Svg.Dom;               // SVG document model
using Aspose.Svg.Dom.Svg;           // SVGSVGElement, SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document with a root <svg> element.
        var doc = new SVGDocument();

        // 2️⃣ Use the builder to set the height attribute (default unit = pixels).
        doc.RootElement
           .Builder()
           .Height(200);               // sets height="200px"

        // 3️⃣ Retrieve the Height property from the root element.
        SVGSVGElement root = doc.RootElement as SVGSVGElement;
        SVGAnimatedLength heightAnim = root.Height;   // ← the API we are describing

        // 4️⃣ The animated length exposes its base (static) value.
        //    (BaseVal is an SVGLength; its Value property holds the numeric part.)
        float heightValue = heightAnim.BaseVal.Value;
        string heightUnit  = heightAnim.BaseVal.UnitType.ToString();

        Console.WriteLine($"SVG canvas height = {heightValue}{heightUnit}");

        // 5️⃣ Save the SVG (optional – shows that the height attribute was written).
        doc.Save("output.svg");
    }
}
