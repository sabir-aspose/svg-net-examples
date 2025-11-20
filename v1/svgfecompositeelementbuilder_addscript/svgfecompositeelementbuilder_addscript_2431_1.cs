using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for the <feComposite> filter primitive
        var feComposite = new SVGFECompositeElementBuilder()
            // (other feComposite configuration could go here)

            // 2. Attach a <script> element to the feComposite
            .AddScript(script =>
            {
                // Example: set the script type and inline JavaScript code
                script.SetAttribute("type", "application/ecmascript");
                script.SetContent(@"function onload(evt) {
                                      console.log('feComposite loaded');
                                   }");
            });

        // 3. (Optional) Add the filter primitive to a document or another filter
        //    – this part depends on the rest of your SVG building code.
        //    For the purpose of this minimal demo we stop here.
    }
}
