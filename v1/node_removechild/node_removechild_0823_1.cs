using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Simple SVG markup with a <g> that contains a <rect> and a <circle>
        string svg = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
            <g id='shapes'>
                <rect id='r1' x='10' y='10' width='50' height='50' fill='red'/>
                <circle id='c1' cx='100' cy='100' r='30' fill='blue'/>
            </g>
        </svg>";

        // 2. Load the SVG into an SvgDocument
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg(svg);

        // 3. Locate the parent <g> element and the <rect> we want to remove
        Element group   = doc.RootElement.QuerySelector("#shapes") as Element;
        Element rect    = group.QuerySelector("#r1") as Element;

        // 4. Remove the rectangle from its parent
        Node removedRect = group.RemoveChild(rect);   // ← Node.RemoveChild in action

        // 5. (Optional) Re‑use the removed node – e.g., append it to the root element
        doc.RootElement.AppendChild(removedRect);

        // 6. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Rectangle removed and re‑added; file saved as output.svg");
    }
}
