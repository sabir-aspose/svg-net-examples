using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SVGDocument();

        // 2️⃣ Define a filter element
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.Id = "myFilter";
        doc.RootElement.AppendChild(filter);

        // 3️⃣ Add a source graphic (the image we will displace)
        var source = doc.CreateElement<SVGFEImageElement>();
        source.SetAttribute("href", "image.png");   // first input (in)
        filter.AppendChild(source);

        // 4️⃣ Add a second input that will act as the displacement map
        var map = doc.CreateElement<SVGFEImageElement>();
        map.SetAttribute("href", "map.png");        // second input (in2)
        filter.AppendChild(map);

        // 5️⃣ Build the <feDisplacementMap> primitive and bind the two inputs
        var displacement = new SVGFEDisplacementMapElementBuilder()
            .In("SourceGraphic")                     // first input (in)
            .In2("MapGraphic")                       // second input (in2) – using a string identifier
            .Scale(30)                               // how strong the displacement is
            .XChannelSelector(SVGFEDisplacementMapElement.SVG_CHANNEL_R)
            .YChannelSelector(SVGFEDisplacementMapElement.SVG_CHANNEL_G)
            .Build();

        // 6️⃣ Append the primitive to the filter
        filter.AppendChild(displacement);

        // 7️⃣ (Optional) read back the In2 value
        SVGAnimatedString in2Value = ((SVGFEDisplacementMapElement)displacement).In2;
        Console.WriteLine($"In2 identifier = {in2Value.BaseVal}");

        // 8️⃣ Save the SVG
        doc.Save("output.svg");
    }
}
