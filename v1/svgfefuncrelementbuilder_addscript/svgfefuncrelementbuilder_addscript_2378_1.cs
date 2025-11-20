using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Builder for the <feFuncR> element
        var funcRBuilder = new SVGFEFuncRElementBuilder();

        // Add a <script> child to the <feFuncR> element
        funcRBuilder.AddScript(scriptBuilder =>
        {
            // The SVGScriptElementBuilder lets you set the script details.
            // Example (properties are part of SVGScriptElementBuilder):
            // scriptBuilder.Type    = "application/ecmascript";
            // scriptBuilder.Content = "console.log('feFuncR script executed');";
        });

        // At this point you can insert funcRBuilder into a filter definition
        // and add the filter to an SVG document. The example focuses only on
        // the AddScript usage, which is the API you asked about.
    }
}
