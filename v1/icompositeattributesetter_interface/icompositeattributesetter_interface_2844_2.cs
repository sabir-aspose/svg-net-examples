using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a <rect> element.  The builder returned by CreateElement
        //    implements ICompositeAttributeSetter.
        var rectBuilder = doc.Root().CreateElement("rect");

        // 3. Cast to the composite setter.
        ICompositeAttributeSetter setter = (ICompositeAttributeSetter)rectBuilder;

        // 4. Set a mixture of attribute categories using the common Attribute method.
        setter.Attribute("x",      "20");      // core attribute
        setter.Attribute("y",      "30");      // core attribute
        setter.Attribute("width",  "150");    // core attribute
        setter.Attribute("height", "80");     // core attribute
        setter.Attribute("fill",   "steelblue"); // presentation attribute
        setter.Attribute("stroke", "black");     // presentation attribute
        setter.Attribute("onclick","alert('Clicked!')"); // event attribute

        // 5. Save the SVG file.
        doc.Save("rectangle.svg");
    }
}
