using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <image> element and attach a script to it.
        var imageBuilder = new SVGImageElementBuilder()
            // (optional) set image attributes here, e.g. .Href("picture.png")
            .AddScript(script => script
                // set the MIME type of the script
                .Type("application/ecmascript")
                // add inline JavaScript code
                .Content("function hello(){ console.log('Hello from SVG script'); }")
            );

        // 3. Append the built element to the document root.
        //    (SVGElementBuilder<T> provides a Build() method that returns the concrete SVG element.)
        svgDoc.Root.AppendChild(imageBuilder.Build());

        // 4. Save the SVG file.
        svgDoc.Save("ImageWithScript.svg");
    }
}
