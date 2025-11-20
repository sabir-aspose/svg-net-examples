using System;
using Aspose.Svg;                     // Core Aspose.SVG types
using Aspose.Svg.DataTypes;           // SVGAnimatedString lives here

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (the file can contain any element
        //    that has a string‑type attribute, e.g. <text id="msg">Hello</text>)
        var doc = new SvgDocument(@"sample.svg");

        // 2. Find the element we are interested in.
        //    Here we look for the element with id="msg".
        var element = doc.GetElementById("msg");

        // 3. The attribute "textContent" is exposed as an SVGAnimatedString.
        //    (All string‑type attributes are wrapped in this class.)
        SVGAnimatedString animatedText = element.TextContent;

        // 4. Get the current value as a plain string.
        string currentText = animatedText.ToString();

        Console.WriteLine($"Current text value: {currentText}");
    }
}
