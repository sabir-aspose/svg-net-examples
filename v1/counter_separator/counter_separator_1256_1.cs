using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class CounterSeparatorDemo
{
    static void Main()
    {
        // 1. Load an SVG that contains a counters() usage.
        //    (The SVG string is kept tiny for the demo.)
        const string svgXml = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
            <style>
                .item::before { content: counters(section, '.' ); }
            </style>
            <g class='item' id='g1'></g>
        </svg>";

        // Parse the SVG document.
        var document = new SVGDocument();
        document.LoadSvg(svgXml);

        // 2. Locate the element whose style contains the counters() function.
        var element = document.GetElementById("g1");

        // 3. Access the computed style and fetch the 'content' property.
        //    The property value is a CSSPrimitiveValue.
        var style = (ICSS2Properties)element.GetComputedStyle();
        var contentValue = (CSSPrimitiveValue)style.GetPropertyValue("content");

        // 4. Convert the primitive value to a Counter object.
        Counter counter = contentValue.GetCounterValue();

        // 5. Read the separator used between nested counters.
        string separator = counter.Separator;

        Console.WriteLine($"Counter separator = \"{separator}\"");
        // Expected output for the sample SVG: Counter separator = "."
    }
}
