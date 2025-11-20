using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // Specific SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains an <mpath> element.
        //    (Assume the file contains:
        //     <svg …>
        //       <path id="myPath" d="M0,0 L100,0"/>
        //       <animateMotion …>
        //         <mpath xlink:href="#myPath"/>
        //       </animateMotion>
        //     </svg>)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Find the first <mpath> element in the document.
        //    The DOM API returns a generic SVGElement; we cast it to SVGMPathElement.
        SVGMPathElement mpath = doc.RootElement
                                   .GetElementsByTagName("mpath")[0] as SVGMPathElement;

        if (mpath == null)
        {
            Console.WriteLine("<mpath> element not found.");
            return;
        }

        // 3. Read the animated href value.
        //    SVGAnimatedString exposes the current (base) value through the BaseVal property.
        string hrefValue = mpath.Href.BaseVal;   // e.g. "#myPath"

        Console.WriteLine($"The <mpath> points to: {hrefValue}");
    }
}
