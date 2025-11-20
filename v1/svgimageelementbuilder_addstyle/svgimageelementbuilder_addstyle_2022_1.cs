using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for an <image> element
        var imageBuilder = new SVGImageElementBuilder()
            // set the image source (href) – the property name is inherited from the base builder
            .Href("https://example.com/logo.png")
            // optional size attributes
            .Width(120)
            .Height(80)

            // Attach a <style> element to the image
            .AddStyle(style => style
                .Type("text/css")          // <style type="text/css">
                .Media("screen")           // <style media="screen">
            );

        // Build the <image> element (the Build method is defined on the base builder)
        var imageElement = imageBuilder.Build();

        // Create a new SVG document and add the image element to its root
        var doc = new Document();
        doc.RootElement.AppendChild(imageElement);

        // Save the SVG file
        doc.Save("image-with-style.svg");
    }
}
