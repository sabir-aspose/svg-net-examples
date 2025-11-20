using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class SvgPercentageDemo
{
    static void Main()
    {
        // 1️⃣ Create an SVGLength that represents “50 %”.
        //    The constructor takes the numeric value and the length‑type constant.
        SVGLength fiftyPercent = new SVGLength(50, SVGLength.SVG_LENGTHTYPE_PERCENTAGE);

        // 2️⃣ Verify that the length type is indeed “percentage”.
        //    (LengthType is the property that returns the type identifier.)
        if (fiftyPercent.LengthType == SVGLength.SVG_LENGTHTYPE_PERCENTAGE)
        {
            Console.WriteLine($"The length is {fiftyPercent.Value}%");
        }

        // 3️⃣ Apply the length to an SVG element (e.g., a rectangle’s width).
        //    Here we create a simple SVG document just to show the assignment.
        var doc   = new SvgDocument();
        var rect  = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("height", "100");                     // absolute value
        rect.SetAttribute("width",  fiftyPercent.Value + "%"); // use the percentage

        doc.Root.AppendChild(rect);
        doc.Save("percentage_example.svg");
    }
}
