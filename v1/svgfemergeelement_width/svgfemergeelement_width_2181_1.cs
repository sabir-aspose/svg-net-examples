using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // contains SVGFEMergeElement
using Aspose.Svg.Dom;       // for generic SVG DOM access

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <filter> with an <feMerge> element.
        //    (Assume the file "sample.svg" exists and the <feMerge> has id="myMerge")
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // 2. Find the <feMerge> element by its id.
            SvgElement mergeElem = doc.GetElementById("myMerge");

            // 3. Cast it to SVGFEMergeElement – this gives access to the Width property.
            if (mergeElem is SVGFEMergeElement feMerge)
            {
                // 4. Read the width attribute (SVGAnimatedLength)
                SVGAnimatedLength widthAnim = feMerge.Width;

                // 5. The actual numeric value is stored in the BaseVal property.
                //    (BaseVal is an SVGLength – we can read its Value and UnitType)
                Console.WriteLine($"<feMerge> width = {widthAnim.BaseVal.Value}{widthAnim.BaseVal.UnitType}");
            }
            else
            {
                Console.WriteLine("Element with id='myMerge' is not an <feMerge>.");
            }
        }
    }
}
