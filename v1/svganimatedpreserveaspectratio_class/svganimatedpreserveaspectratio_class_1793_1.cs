using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;          // SVGPreserveAspectRatio, SVGAnimatedPreserveAspectRatio

class PreserveAspectRatioDemo
{
    static void Main()
    {
        // Load an SVG file (or create a new one)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var root = doc.RootElement;

        // The preserveAspectRatio attribute is exposed as an animated value
        SVGAnimatedPreserveAspectRatio animatedPar = root.PreserveAspectRatio;

        // 1️⃣ Read the static (base) value
        SVGPreserveAspectRatio baseVal = animatedPar.BaseVal;
        Console.WriteLine("Base value: " + baseVal);

        // 2️⃣ Change the static value – e.g., set to "xMidYMid meet"
        baseVal.Align = SVGPreserveAspectRatioAlign.XMidYMid;
        baseVal.MeetOrSlice = SVGPreserveAspectRatioMeetOrSlice.Meet;
        animatedPar.BaseVal = baseVal;   // apply the change

        // 3️⃣ (If an animation were present) read the current animated value
        SVGPreserveAspectRatio animVal = animatedPar.AnimVal;
        Console.WriteLine("Animated value: " + animVal);

        // 4️⃣ Show the string representation provided by ToString()
        Console.WriteLine("ToString(): " + animatedPar.ToString());

        // Save the modified SVG
        doc.Save("sample_modified.svg");

        // Clean‑up
        animatedPar.Dispose();
        doc.Dispose();
    }
}
