using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;          // filter‑primitive classes
using Aspose.Svg.Dom;               // SVG DOM base classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document with a builder
        var doc = new SVGDocument();
        var builder = new SVGBuilder(doc);

        // 2️⃣ Define a filter (id = "invRed")
        builder.AddFilter(filter =>
        {
            // <feComponentTransfer result="inv">
            var compTransfer = filter.CreateElement<SVGFEComponentTransferElement>();
            compTransfer.Result = new SVGAnimatedString("inv");

            // <feFuncR type="table" tableValues="1 0"/>
            var funcR = compTransfer.CreateElement<SVGFEFuncRElement>();
            funcR.Type = new SVGAnimatedEnumeration(SVGFEFuncRElement.FuncType.Table);
            funcR.TableValues = new SVGAnimatedNumberList("1 0");
            compTransfer.AppendChild(funcR);

            filter.AppendChild(compTransfer);
        })
        .SetAttribute("id", "invRed");   // give the filter an id

        // 3️⃣ Draw a rectangle and apply the filter
        var rect = builder.CreateElement<SVGRectElement>();
        rect.X = new SVGAnimatedLength(10);
        rect.Y = new SVGAnimatedLength(10);
        rect.Width = new SVGAnimatedLength(180);
        rect.Height = new SVGAnimatedLength(80);
        rect.Fill = new SVGPaint("red");
        rect.SetAttribute("filter", "url(#invRed)");
        builder.RootElement.AppendChild(rect);

        // 4️⃣ Save the SVG
        doc.Save("output.svg");
    }
}
