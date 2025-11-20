using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1️⃣ Simple SVG that contains a <tspan>
        const string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg'>
            <text x='10' y='20'>Hello <tspan class='highlight' fill='red'>World</tspan></text>
        </svg>";

        // 2️⃣ Load the SVG document
        using (var doc = SvgDocument.Load(svg))
        {
            // 3️⃣ Locate the first <tspan> element.
            //    GetElementsByTagName returns a NodeList; we cast the first item.
            var tspan = (SVGTSpanElement)doc.RootElement
                                            .GetElementsByTagName("tspan")[0];

            // 4️⃣ Read existing attributes
            string classAttr = tspan.Attributes["class"]?.Value;   // "highlight"
            string fillAttr   = tspan.Attributes["fill"]?.Value;   // "red"

            // 5️⃣ Modify the class list (adds a new CSS class)
            tspan.ClassList.Add("bold");

            // 6️⃣ Output some useful information
            Console.WriteLine($"class attribute   : {classAttr}");
            Console.WriteLine($"fill attribute    : {fillAttr}");
            Console.WriteLine($"new class list    : {tspan.ClassList}");
            Console.WriteLine($"child element cnt : {tspan.ChildElementCount}");
            Console.WriteLine($"base URI          : {tspan.BaseURI}");
        }
    }
}
