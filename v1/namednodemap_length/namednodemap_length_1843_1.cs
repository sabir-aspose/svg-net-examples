using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG file (or create one on‑the‑fly)
        var doc = new SVGDocument("sample.svg");          // <-- your SVG path

        // Get the root <svg> element
        SvgSvgElement root = (SvgSvgElement)doc.RootElement;

        // The attribute collection of the element
        NamedNodeMap attrs = root.Attributes;

        // 1️⃣ How many attributes are present?
        Console.WriteLine($"Number of attributes: {attrs.Length}");

        // 2️⃣ Iterate through them using the indexer (0 … Length‑1)
        for (int i = 0; i < attrs.Length; i++)
        {
            Attr attr = attrs[i];          // index‑based accessor
            Console.WriteLine($"{attr.Name} = {attr.Value}");
        }

        // 3️⃣ You can also fetch a specific attribute by name
        Attr width = attrs["width"];       // name‑based accessor
        if (width != null)
            Console.WriteLine($"Width attribute value: {width.Value}");
    }
}
