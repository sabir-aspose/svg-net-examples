using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty DocumentFragment
        DocumentFragment fragment = new DocumentFragment();

        // 2. Set its outer markup – this parses the string and builds the node tree
        fragment.OuterHTML = @"
            <g id='myGroup'>
                <rect x='10' y='10' width='80' height='80' fill='green'/>
                <text x='50' y='55' font-size='20' text-anchor='middle' fill='white'>SVG</text>
            </g>";

        // 3. Read back the outer markup (the same string, formatted by the library)
        string html = fragment.OuterHTML;
        Console.WriteLine("Fragment outer HTML:");
        Console.WriteLine(html);

        // 4. (Optional) Insert the fragment into an SVG document and save it
        using (var doc = new SVGDocument())
        {
            // The root <svg> element is created automatically
            doc.RootElement.AppendChild(fragment);
            doc.Save("output.svg");
        }
    }
}
