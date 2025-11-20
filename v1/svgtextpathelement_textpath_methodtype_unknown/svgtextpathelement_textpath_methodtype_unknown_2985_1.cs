using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Svg;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <textPath>.
        string svgXml =
        @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
            <defs>
                <path id='myPath' d='M10 50 L190 50'/>
            </defs>
            <text>
                <textPath href='#myPath'>Hello world</textPath>
            </text>
          </svg>";

        using var document = new SVGDocument(svgXml);

        // 2. Find the <textPath> element.
        var textPath = (SVGTextPathElement)document
            .GetElementsByTagName("textPath")[0];

        // 3. Read the current method value (the underlying ushort).
        //    SVGAnimatedEnumeration exposes the BaseVal as ushort.
        ushort methodValue = textPath.Method.BaseVal;

        // 4. Detect an unknown method.
        if (methodValue == SVGTextPathElement.TEXTPATH_METHODTYPE_UNKNOWN)
        {
            Console.WriteLine("The <textPath> method attribute is unknown or invalid.");
        }
        else
        {
            Console.WriteLine($"Method value is known (enum id = {methodValue}).");
        }
    }
}
