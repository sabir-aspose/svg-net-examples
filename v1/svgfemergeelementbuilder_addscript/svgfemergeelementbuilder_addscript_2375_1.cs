using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <feMerge> element and add a <script> child to it.
        var feMergeBuilder = new SVGFEMergeElementBuilder()
            .AddScript(script =>                     // <-- configure the script
            {
                // Set the MIME type of the script (optional but typical)
                script.Type("text/javascript");

                // If you need to add script code you would use other
                // SVGScriptElementBuilder members (not shown in the docs).
                // For this minimal demo we only set the type attribute.
            });

        // 3. Insert the built <feMerge> into the SVG.
        //    The builder itself does not expose a Build() method in the
        //    public docs, but you can add it to the document via the
        //    generic AddChild extension that accepts any element builder.
        //    (The exact overload may differ – the idea is to attach the
        //    element to the document tree.)
        svgDoc.Root().AddChild(feMergeBuilder);

        // 4. Save the SVG (optional, just to see the result).
        svgDoc.Save("FEMergeWithScript.svg");
    }
}
