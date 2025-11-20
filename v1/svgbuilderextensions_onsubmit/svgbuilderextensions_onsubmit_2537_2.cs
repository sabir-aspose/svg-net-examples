using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builders
using Aspose.Svg.Dom;              // for working with the SVG DOM

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <form> element and attach an onsubmit handler.
        //    Any builder that implements ISVGElementBuilder & IGlobalEventAttributeSetter
        //    (here we use SvgElementBuilder<T>) can use OnSubmit().
        var formBuilder = new SvgElementBuilder<SvgFormElement>("form")
                              .OnSubmit("return validateForm();");   // JavaScript

        // 3. Add a simple input element to the form (optional, just to make the SVG valid).
        formBuilder.AddChild(new SvgElementBuilder<SvgInputElement>("input")
                                 .SetAttribute("type", "text")
                                 .SetAttribute("name", "username"));

        // 4. Append the built form to the root <svg> element.
        svgDoc.RootElement.AppendChild(formBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("FormWithOnSubmit.svg");
    }
}
