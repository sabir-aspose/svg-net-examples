using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // filter‑related classes
using Aspose.Svg.DataTypes;        // SVGAnimatedString

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with <feDropShadow>.
        //    (Here we create a simple SVG document programmatically.)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // <defs><filter id="myFilter"><feDropShadow in="SourceGraphic" dx="2" dy="2" stdDeviation="3"/></filter></defs>
        var defs = doc.CreateElement("defs");
        root.AppendChild(defs);

        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        defs.AppendChild(filter);

        var dropShadow = (SVGFEDropShadowElement)doc.CreateElement("feDropShadow");
        dropShadow.SetAttribute("in", "SourceGraphic");
        dropShadow.SetAttribute("dx", "2");
        dropShadow.SetAttribute("dy", "2");
        dropShadow.SetStdDeviation(3, 3);   // method confirmed in the docs
        filter.AppendChild(dropShadow);

        // 2. Retrieve the <feDropShadow> element and read its In1 value.
        var feDropShadow = (SVGFEDropShadowElement)filter.GetElementsByTagName("feDropShadow")[0];
        SVGAnimatedString inAttr = feDropShadow.In1;   // read‑only property
        Console.WriteLine($"feDropShadow 'in' attribute = {inAttr.ToString()}");
    }
}
