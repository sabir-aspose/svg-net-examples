using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;   // for SVGPreserveAspectRatio constants

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <view> element.
        using (var doc = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <view> element (it derives from SVGViewElement).
            var view = doc.RootElement.GetElementsByTagName("view")[0] as SVGViewElement;
            if (view == null)
            {
                Console.WriteLine("No <view> element found.");
                return;
            }

            // 3. Read the current preserveAspectRatio value.
            SVGAnimatedPreserveAspectRatio animated = view.PreserveAspectRatio;
            SVGPreserveAspectRatio current = animated.BaseVal;   // base (non‑animated) value

            Console.WriteLine($"Current Align      : {current.Align}");
            Console.WriteLine($"Current MeetOrSlice: {current.MeetOrSlice}");

            // 4. Change the attribute – e.g. align to "xMidYMid" and use "slice".
            current.Align      = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMID;
            current.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE;

            // 5. Save the modified SVG.
            doc.Save("sample_modified.svg");
            Console.WriteLine("Modified SVG saved.");
        }
    }
}
