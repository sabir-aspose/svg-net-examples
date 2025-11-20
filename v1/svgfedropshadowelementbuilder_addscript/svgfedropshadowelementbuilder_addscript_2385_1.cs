using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feDropShadow> primitive.
        //    (The exact way to add a filter is omitted – focus is on AddScript.)
        var dropShadowBuilder = new SVGFEDropShadowElementBuilder();

        // 3. Add a <script> element to the <feDropShadow> primitive.
        dropShadowBuilder.AddScript(script =>
        {
            // Set the MIME type of the script (required attribute for <script>).
            script.Type("text/javascript");
            // Additional script configuration (e.g., .Href(...), .Content(...))
            // could be added here if those methods are available.
        });

        // 4. (Optional) Attach the built filter to the document and save.
        //    The attachment code depends on the rest of your builder usage.
        //    svgDoc.RootElement.AddFilter("myFilter", dropShadowBuilder);
        //    svgDoc.Save("output.svg");
    }
}
