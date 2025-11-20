using System;
using Aspose.Svg.DataTypes;          // SVGAnimatedAngle lives in this namespace

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Obtain an SVGAnimatedAngle instance.
        //    In a real scenario you would get it from an
        //    element’s animated property, e.g.:
        //        SVGAnimatedAngle angle = element.Rotate;
        //    Here we just illustrate the usage with a placeholder.
        // -------------------------------------------------
        SVGAnimatedAngle angle = GetAnimatedAngleFromSomeSvgElement();

        // 2. Convert the instance to its string form.
        string angleText = angle.ToString();

        // 3. Show the result.
        Console.WriteLine($"The animated angle is: {angleText}");
    }

    // -----------------------------------------------------------------
    // Helper that pretends to retrieve an SVGAnimatedAngle.
    // Replace the body with actual SVG‑document logic in your code.
    // -----------------------------------------------------------------
    private static SVGAnimatedAngle GetAnimatedAngleFromSomeSvgElement()
    {
        // In practice you would load an SVG document, locate an element,
        // and read its animated angle property. The returned object is
        // an instance of SVGAnimatedAngle, on which ToString() can be called.
        // For this minimal demo we simply return null to keep the code
        // compile‑ready; the focus is on the ToString() usage.
        return null;
    }
}
