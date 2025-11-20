using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Attributes;   // contains the setter interfaces

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var svgBuilder = new SvgDocumentBuilder();

        // 2. Add a rectangle element and obtain the generic element builder
        var rectBuilder = svgBuilder
            .AddElement("rect")                     // creates <rect>
            .SetAttribute("x", "10")
            .SetAttribute("y", "20")
            .SetAttribute("width", "200")
            .SetAttribute("height", "100")
            .SetAttribute("fill", "steelblue");

        // 3. Cast to ICommonEventAttributeSetter to set common event attributes
        if (rectBuilder is ICommonEventAttributeSetter eventSetter)
        {
            // The exact method names are defined by the interface; they follow
            // the pattern SetOn<EventName>(string script).  For illustration:
            eventSetter.SetOnClick("alert('Rectangle clicked!');");
            eventSetter.SetOnLoad("console.log('Rectangle loaded');");
        }

        // 4. Build the document and save it
        using (var document = svgBuilder.Build())
        {
            document.Save("output.svg");
        }

        Console.WriteLine("SVG with event attributes saved as output.svg");
    }
}
