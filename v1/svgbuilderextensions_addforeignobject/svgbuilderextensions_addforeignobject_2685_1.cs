using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a <foreignObject> to the root <svg> element.
        //    The lambda receives an SVGForeignObjectElementBuilder that
        //    can be used to set attributes and the inner HTML.
        svgDoc.Root.AddForeignObject(foreign =>
        {
            // Example attribute settings (the actual methods are provided by
            // SVGForeignObjectElementBuilder – see the API docs for the full list).
            foreign.X("20")
                   .Y("30")
                   .Width("150")
                   .Height("80");

            // Insert raw HTML/XHTML content that will be rendered inside the foreignObject.
            foreign.AddHtml(html => 
                html.Content(
                    "<div xmlns=\"http://www.w3.org/1999/xhtml\">" +
                    "Hello <b>World</b>" +
                    "</div>"));
        });

        // 3. Save the resulting SVG file.
        svgDoc.Save("foreignObject.svg");
    }
}
