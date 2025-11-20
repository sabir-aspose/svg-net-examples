using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (or create a new empty document)
        SvgDocument svgDoc = new SvgDocument("sample.svg");

        // Create a new DocumentFragment instance
        DocumentFragment fragment = new DocumentFragment();

        // ---- Set the fragment's contents -------------------------------------------------
        // The string can contain any valid SVG markup.
        fragment.InnerHTML = @"
            <g id='myGroup'>
                <rect x='10' y='10' width='80' height='40' fill='lightblue'/>
                <text x='20' y='35' font-size='12' fill='black'>Hello</text>
            </g>";

        // ---- Read back the markup -------------------------------------------------------
        Console.WriteLine("Fragment InnerHTML after setting:");
        Console.WriteLine(fragment.InnerHTML);

        // (Optional) Attach the fragment to the document.
        // The root <svg> element is accessible via svgDoc.RootElement.
        // AppendChild is a method of Node, which DocumentFragment inherits.
        svgDoc.RootElement.AppendChild(fragment);

        // Save the modified SVG
        svgDoc.Save("output.svg");
    }
}
