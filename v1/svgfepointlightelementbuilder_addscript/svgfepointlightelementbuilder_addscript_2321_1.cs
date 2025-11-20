using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for the <fePointLight> element.
        var pointLightBuilder = new SVGFEPointLightElementBuilder();

        // 2. Add an inline script to the element.
        pointLightBuilder.AddScript(script =>
        {
            // The SVGScriptElementBuilder provides methods such as
            // Type(string), Src(string) and Content(string) to set the script.
            // Here we set an ECMAScript type and a tiny inline script.
            script.Type("application/ecmascript");
            script.Content("console.log('fePointLight script executed');");
        });

        // 3. The builder now contains the script configuration.
        //    It can be added to a filter definition and the filter can be
        //    attached to an SVG document (omitted for brevity).
    }
}
