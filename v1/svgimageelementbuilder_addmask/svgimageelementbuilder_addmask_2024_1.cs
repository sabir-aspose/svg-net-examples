using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build an <image> element and add a mask to it.
        var imageBuilder = new SVGImageElementBuilder()
            // set the image position and size
            .X(0).Y(0).Width(200).Height(200)
            // reference an external raster image (replace with a real URL or file path)
            .Href("https://example.com/sample.png")
            // define the mask that will be applied to the image
            .AddMask(mask =>
            {
                // mask size – same as the image for simplicity
                mask.X(0).Y(0).Width(200).Height(200);

                // the mask content – a white circle that lets the image show through
                mask.AddCircle(circle => circle.Cx(100).Cy(100).R(80).Fill("white"));
            });

        // 3. Append the built <image> element (with its mask) to the root <svg>.
        doc.RootElement.AppendChild(imageBuilder.Build());

        // 4. Save the result.
        doc.Save("masked-image.svg");
    }
}
