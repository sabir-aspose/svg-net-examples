using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for the <feFuncA> element
        var feFuncABuilder = new SVGFEFuncAElementBuilder()
            // Attach a script to this element
            .AddScript(script => 
            {
                // Example of configuring the script element
                // (the exact setter methods are provided by SVGScriptElementBuilder)
                script.SetAttribute("type", "application/ecmascript");
                script.SetContent(@"
                    function onFuncALoad() {
                        console.log('feFuncA script executed');
                    }
                    onFuncALoad();
                ");
            });

        // At this point you have an <feFuncA> element that contains the <script> child.
        // The builder can be added to a filter or to the SVG document as needed.
        // For brevity the surrounding filter/document creation is omitted.
    }
}
