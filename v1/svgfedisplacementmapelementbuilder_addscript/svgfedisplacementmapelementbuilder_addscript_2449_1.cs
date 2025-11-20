using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build an <feDisplacementMap> element and attach a script to it.
        var displacementMap = new SVGFEDisplacementMapElementBuilder()
            .AddScript(script =>
            {
                // ---- configure the <script> element here ----
                // Example (the actual SVGScriptElementBuilder methods are
                // documented in the API, but the call pattern is the same):
                // script.SetAttribute("type", "application/ecmascript");
                // script.SetContent(
                //     "function onFilterLoad(evt) { console.log('feDisplacementMap loaded'); }");
                // ------------------------------------------------
            });

        // At this point `displacementMap` contains the <feDisplacementMap>
        // element with the nested <script>. You can add it to a filter,
        // attach the filter to a shape, and finally save the SVG document.
        // (The surrounding document‑building steps are omitted for brevity.)
    }
}
