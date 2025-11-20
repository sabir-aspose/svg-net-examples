using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <set> element that will change the "fill" attribute
        //    of a rectangle to red after 2 seconds and keep it for 3 seconds.
        var setBuilder = new SVGSetElementBuilder();

        // The following calls are defined by the animation‑related interfaces.
        // (Exact method names are provided by those interfaces; they are
        //  available after adding the Aspose.Svg NuGet package.)
        setBuilder.SetTargetAttribute("fill");          // attribute to animate
        setBuilder.SetTo("red");                        // value to set
        setBuilder.SetBegin("2s");                      // when the animation starts
        setBuilder.SetDur("3s");                        // how long it lasts

        // 3. Add the built <set> element to the document.
        doc.RootElement.AppendChild(setBuilder.Build());

        // 4. (Optional) Save the SVG to a file to see the result.
        doc.Save("set-animation.svg");
    }
}
