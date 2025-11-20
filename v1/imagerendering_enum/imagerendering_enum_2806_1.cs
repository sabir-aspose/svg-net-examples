using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Add an <image> element that references a bitmap.
        var img = svgDoc.Root.CreateElement("image");
        img.SetAttribute("href", "https://example.com/picture.png");   // source image
        img.SetAttribute("x", "0");
        img.SetAttribute("y", "0");
        img.SetAttribute("width", "200");
        img.SetAttribute("height", "150");

        // 3. Apply the ImageRendering enum – we want the highest quality.
        //    The enum value is converted to the corresponding SVG keyword.
        img.SetAttribute(
            "image-rendering",
            ImageRendering.OptimizeQuality.ToString().ToLowerInvariant());

        // 4. Append the image to the SVG root.
        svgDoc.Root.AppendChild(img);

        // 5. Save the SVG file.
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG with image‑rendering set to OptimizeQuality saved.");
    }
}
