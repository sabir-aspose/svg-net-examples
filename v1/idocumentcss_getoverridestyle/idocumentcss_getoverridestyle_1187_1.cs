using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the element we want to style (by id in this case)
        Element rect = doc.GetElementById("myRect");   // <rect id="myRect" …/>

        // 3. Obtain the CSS view of the document
        IDocumentCSS cssDoc = (IDocumentCSS)doc;

        // 4. Get (or create) the override style for the element.
        //    No pseudo‑element is needed, so pass null.
        ICSSStyleDeclaration overrideStyle = cssDoc.GetOverrideStyle(rect, null);

        // 5. Set a CSS property – the only way exposed in the docs is via CSSText.
        //    Here we change the fill colour to red.
        overrideStyle.CSSText = "fill: red; stroke: black; stroke-width: 2;";

        // 6. (Optional) Save the modified SVG or render it.
        doc.Save("sample_modified.svg");
        // doc.RenderTo("sample_modified.png");   // requires a rendering target
    }
}
