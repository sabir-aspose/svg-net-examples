using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SvgDocument();

        // 2. Obtain a builder for a <rect> element.
        //    The builder implements IXAttributeSetter, IYAttributeSetter and IAttributeSetter.
        IElementBuilder rectBuilder = document.RootElement
                                               .CreateElement("rect")
                                               .AsBuilder();

        // 3. Set the mandatory width and height attributes (using the generic Attribute method).
        ((IAttributeSetter)rectBuilder).Attribute("width",  "100");
        ((IAttributeSetter)rectBuilder).Attribute("height", "50");

        // 4. Set the X coordinate – the builder also implements IXAttributeSetter.
        ((IAttributeSetter)rectBuilder).Attribute("x", "20");

        // 5. Set the Y coordinate via the IYAttributeSetter marker.
        //    Because the builder implements IYAttributeSetter we know that "y" is valid.
        ((IAttributeSetter)rectBuilder).Attribute("y", "30");

        // 6. Append the built rectangle to the SVG root.
        document.RootElement.AppendChild(rectBuilder.Build());

        // 7. Save the SVG to a file (or stream).
        document.Save("rectangle.svg");
        Console.WriteLine("SVG file created.");
    }
}
