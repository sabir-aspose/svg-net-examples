using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        doc.Root.AddFilter(filter => filter
            // 3. Inside the filter add a lighting primitive (feDistantLight).
            .AddFeDistantLight(distant => distant
                // 4. Attach a <script> element to the lighting primitive.
                .AddScript(script => script
                    // 5. Configure the script – set its type attribute.
                    .Type("text/javascript")
                    // (you could also call .Href("myScript.js") or add inline code
                    //  via other SVGScriptElementBuilder members if needed)
                )
            )
        );

        // 6. Save the SVG (optional – just to see the result).
        doc.Save("lighting-with-script.svg");
    }
}
