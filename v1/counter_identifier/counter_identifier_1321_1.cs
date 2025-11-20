using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG that uses a CSS counter, e.g.:
        // <text style="content: counter(myCounter);">...</text>
        var doc = new SVGDocument("counter.svg");

        // Get the first <text> element (the one that uses the counter)
        var textElem = (SVGElement)doc.RootElement.GetElementsByTagName("text")[0];

        // Obtain the computed style for that element
        var computedStyle = textElem.GetComputedStyle();

        // The 'content' property holds the counter function
        var contentValue = (CSSPrimitiveValue)computedStyle.GetPropertyValue("content");

        // Extract the Counter object from the CSS value
        Counter counter = contentValue.GetCounterValue();

        // Identifier is the name of the counter (e.g. "myCounter")
        string counterId = counter.Identifier;

        Console.WriteLine($"Counter identifier: {counterId}");
    }
}
