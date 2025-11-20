using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Attributes;   // <-- contains DOMConstructorAttribute

// 1. Define a custom SVG element and mark it as a W3C DOM constructor
[DOMConstructor]                     // <- tells Aspose.SVG this class is a DOM constructor
public sealed class MyCustomRect : SvgRectElement
{
    // You can add custom behaviour here if needed
    public MyCustomRect(SvgDocument doc) : base(doc) { }
}

class Program
{
    static void Main()
    {
        // 2. Create a new SVG document
        using (var document = new SvgDocument())
        {
            // 3. Use reflection to find the constructor marked with DOMConstructorAttribute
            var ctor = typeof(MyCustomRect).GetConstructor(new[] { typeof(SvgDocument) });
            var customRect = (SvgRectElement)ctor.Invoke(new object[] { document });

            // 4. Set some basic attributes
            customRect.SetAttribute("x", "10");
            customRect.SetAttribute("y", "20");
            customRect.SetAttribute("width", "100");
            customRect.SetAttribute("height", "50");
            customRect.SetAttribute("fill", "orange");

            // 5. Append the custom element to the root <svg> node
            document.RootElement.AppendChild(customRect);

            // 6. Save the SVG (optional – just to prove it works)
            document.Save("custom_rect.svg");
        }

        Console.WriteLine("SVG with custom element created.");
    }
}
