using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and extensions

class Program
{
    static void Main()
    {
        // 1️⃣ Create a document builder (the root <svg> element)
        var svgBuilder = new SvgDocumentBuilder();

        // 2️⃣ Set the onunload script – this will be written as the `onunload` attribute
        svgBuilder.OnUnload("console.log('SVG document has been unloaded');");

        // 3️⃣ (optional) add a simple shape so the file is not empty
        svgBuilder
            .AddCircle()
                .SetAttribute("cx", "50")
                .SetAttribute("cy", "50")
                .SetAttribute("r",  "40")
                .SetAttribute("fill", "orange");

        // 4️⃣ Build the SVG document
        var svgDocument = svgBuilder.Build();

        // 5️⃣ Save it to a file
        svgDocument.Save("example.svg");
    }
}
