using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces and extensions

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build an <input> element (a form element that can be validated).
        //    The concrete builder class is not shown in the documentation,
        //    but any builder that implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter can be used.
        var inputBuilder = new SvgElementBuilder("input")   // placeholder class
            .OnInvalid("alert('The value is invalid!');") // <-- set oninvalid attribute
            .SetAttribute("type", "text")                // ordinary attribute
            .SetAttribute("required", "true");           // make it required

        // 3. Add the built element to the document.
        doc.RootElement.AppendChild(inputBuilder.Build());

        // 4. Save the SVG (optional – just to see the result).
        doc.Save("invalid-example.svg");
    }
}

/* -------------------------------------------------------------
   Note:
   * `SvgElementBuilder` is used here as an illustrative builder that
     implements the required interfaces. In a real project you would
     use the actual builder class provided by Aspose.SVG (e.g.
     `SvgDocumentBuilder`, `SvgElementBuilder`, etc.).
   * The only API element taken from the official reference is
     `OnInvalid<TBuilder>(this TBuilder builder, string value)`.
   ------------------------------------------------------------- */
