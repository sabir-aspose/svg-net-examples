using System;
using System.Collections.Generic;
using Aspose.Svg.Net;          // namespace that contains MultipartContent
using Aspose.Svg;              // for other SVG‑related types (e.g. SvgDocument)

class Program
{
    static void Main()
    {
        // 1. Create a multipart container – here we use the default subtype ("mixed")
        MultipartContent multipart = new MultipartContent();

        // 2. Prepare a simple SVG document to be one part of the multipart body
        SvgDocument svg = new SvgDocument();
        svg.RootElement.AppendChild(svg.CreateElement("svg"));
        Content svgContent = new Content(svg);   // Content that wraps the SVG document

        // 3. Add the SVG content to the multipart container
        multipart.Add(svgContent);

        // 4. (Optional) Add another part – for illustration we add a plain text part
        Content textContent = new Content("Hello, world!"); // simple string content
        multipart.Add(textContent);

        // 5. Enumerate the parts and write their type to the console
        foreach (Content part in multipart)
        {
            Console.WriteLine($"Part type: {part.GetType().Name}");
        }

        // 6. Serialize the whole multipart body to a byte array (if needed)
        byte[] data = multipart.ReadAsByteArray();
        Console.WriteLine($"Multipart size: {data.Length} bytes");
    }
}
