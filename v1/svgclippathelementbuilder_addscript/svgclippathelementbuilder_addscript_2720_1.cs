using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create the root SVG builder
        var svg = new SVGDocumentBuilder()
            // Define a clipPath with id="myClip"
            .AddClipPath("myClip", clip =>
            {
                // Add a simple rectangle that will be clipped
                clip.AddRect(0, 0, 200, 200);

                // Insert a <script> element inside the clipPath
                clip.AddScript(script =>
                {
                    // Set the script MIME type (required attribute)
                    script.Type("text/javascript");
                    // Inline script content – using the generic SetContent method is not exposed,
                    // so we demonstrate a simple external reference instead:
                    script.Href("https://example.com/clipScript.js");
                });
            })
            // Use the clipPath on a visible shape
            .AddRect(0, 0, 300, 300)
                .ClipPath("myClip")
            .Build();

        // Save the SVG to a file
        svg.Save("ClipPathWithScript.svg");
    }
}
